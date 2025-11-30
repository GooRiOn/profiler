import React, { useState, useEffect, useRef, useCallback } from 'react';
import { useAuth } from '../context/AuthContext';
import { useKeystrokeCapture } from '../hooks/useKeystrokeCapture';
import { profilerService } from '../services/api';
import { IdentifyResponse } from '../types';
import './TypingTest.css';

const SENTENCES = [
  "The quick brown fox jumps over the lazy dog near the riverbank while the sun sets behind the mountains casting long shadows across the valley below. Birds fly overhead searching for their nests as the evening breeze carries the scent of wildflowers through the air. The peaceful scene reminds us of simpler times when life moved at a slower pace and people took time to appreciate the beauty around them.",
  "Programming is the art of telling a computer what to do in a precise and logical manner that leaves no room for ambiguity or misinterpretation. Every line of code represents a decision made by a developer who carefully considered the implications of their choices. The best programmers understand that writing code is not just about making things work but about creating systems that are maintainable, scalable, and elegant in their simplicity.",
  "Every great developer was once a beginner who faced countless challenges and made numerous mistakes along the way to mastery. The journey from novice to expert requires patience, persistence, and an unwavering commitment to continuous learning. Those who succeed understand that failure is not the opposite of success but rather an essential stepping stone on the path to achieving greatness in their craft.",
  "The best way to predict the future is to create it yourself through deliberate action and careful planning that takes into account both opportunities and obstacles. Innovation requires the courage to challenge conventional wisdom and the creativity to imagine possibilities that others cannot see. True visionaries understand that the future belongs to those who are willing to take risks and push beyond the boundaries of what is currently possible.",
  "Clean code always looks like it was written by someone who cares deeply about their craft and takes pride in producing work of the highest quality. Every variable name, every function, and every class should communicate its purpose clearly to anyone who reads it. The mark of a true professional is code that not only works correctly but also serves as documentation for future developers who will maintain and extend it.",
  "Debugging is twice as hard as writing the code in the first place, which is why experienced developers invest significant effort in writing code that is easy to understand and test. When bugs do occur, the ability to quickly identify and fix them depends on having a deep understanding of the system and its components. The best debugging strategy is prevention through careful design, thorough testing, and disciplined coding practices.",
  "Simplicity is the soul of efficiency in software development, yet achieving simplicity requires tremendous effort and expertise. It is easy to build complex systems that are difficult to understand and maintain, but it takes real skill to create solutions that are both powerful and elegant. The greatest software architects know that every feature added increases complexity, so they carefully evaluate each addition against the principle of doing more with less.",
  "A good programmer looks both ways before crossing a one-way street because they understand that assumptions are the root cause of many software bugs and security vulnerabilities. Defensive programming means anticipating edge cases, validating inputs, and never trusting data that comes from external sources. The habits that make code robust and secure are the same habits that make programmers effective problem solvers in all areas of life.",
  "The only way to learn a new programming language is by writing programs that solve real problems and challenge you to think in new ways about familiar concepts. Reading documentation and tutorials provides a foundation, but true understanding comes only through hands-on practice and experimentation. The most effective learners embrace the discomfort of not knowing and use each mistake as an opportunity to deepen their understanding.",
  "First solve the problem then write the code to implement it, because jumping straight into coding without understanding the requirements leads to wasted effort and frustration. Taking time to analyze the problem, identify constraints, and design a solution before writing any code actually saves time in the long run. The discipline of thinking before coding is what separates professional developers from amateurs who confuse activity with progress.",
];

const TEST_DURATION = 15;

const TypingTest: React.FC = () => {
  const { isAuthenticated, isIncognito } = useAuth();
  const {
    events,
    startCapture,
    stopCapture,
    clearEvents,
    handleKeyDown,
    handleKeyUp,
  } = useKeystrokeCapture();

  const [currentSentence, setCurrentSentence] = useState('');
  const [userInput, setUserInput] = useState('');
  const [timeLeft, setTimeLeft] = useState(TEST_DURATION);
  const [isRunning, setIsRunning] = useState(false);
  const [isReady, setIsReady] = useState(true);
  const [showResults, setShowResults] = useState(false);
  const [identifyResult, setIdentifyResult] = useState<IdentifyResponse | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState('');
  const [testCount, setTestCount] = useState(0);

  const inputRef = useRef<HTMLInputElement>(null);
  const sentenceRef = useRef<HTMLDivElement>(null);
  const currentCharRef = useRef<HTMLSpanElement>(null);
  const hasStartedRef = useRef(false);
  const eventsRef = useRef(events);

  // Keep eventsRef in sync
  useEffect(() => {
    eventsRef.current = events;
  }, [events]);

  const getRandomSentence = useCallback(() => {
    const randomIndex = Math.floor(Math.random() * SENTENCES.length);
    return SENTENCES[randomIndex];
  }, []);

  const resetTest = useCallback(() => {
    setCurrentSentence(getRandomSentence());
    setUserInput('');
    setTimeLeft(TEST_DURATION);
    setIsRunning(false);
    setIsReady(true);
    setShowResults(false);
    setIdentifyResult(null);
    setError('');
    clearEvents();
    hasStartedRef.current = false;
    if (sentenceRef.current) {
      sentenceRef.current.scrollTop = 0;
    }
    setTimeout(() => inputRef.current?.focus(), 0);
  }, [getRandomSentence, clearEvents]);

  const startTest = useCallback(() => {
    if (hasStartedRef.current) return;
    hasStartedRef.current = true;
    setIsRunning(true);
    setIsReady(false);
    startCapture();
  }, [startCapture]);

  const endTest = useCallback(async () => {
    setIsRunning(false);
    stopCapture();
    setShowResults(true);

    const currentEvents = eventsRef.current;

    if (currentEvents.length < 5) {
      setError('Not enough typing data captured. Please try again.');
      return;
    }

    setIsSubmitting(true);

    try {
      const sessionData = {
        platform: 'web',
        events: currentEvents,
      };

      if (isAuthenticated) {
        await profilerService.submitSession(sessionData);
        setTestCount((prev) => prev + 1);
      } else if (isIncognito) {
        const result = await profilerService.identifyUser(sessionData);
        setIdentifyResult(result);
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to process typing data');
    } finally {
      setIsSubmitting(false);
    }
  }, [isAuthenticated, isIncognito, stopCapture]);

  // Timer effect - using ref for endTest to avoid dependency issues
  const endTestRef = useRef(endTest);
  useEffect(() => {
    endTestRef.current = endTest;
  }, [endTest]);

  useEffect(() => {
    let timerId: NodeJS.Timeout | null = null;

    if (isRunning && timeLeft > 0) {
      timerId = setInterval(() => {
        setTimeLeft((prev) => {
          if (prev <= 1) {
            if (timerId) clearInterval(timerId);
            endTestRef.current();
            return 0;
          }
          return prev - 1;
        });
      }, 1000);
    }

    return () => {
      if (timerId) {
        clearInterval(timerId);
      }
    };
  }, [isRunning]);

  useEffect(() => {
    setCurrentSentence(getRandomSentence());
    inputRef.current?.focus();
  }, [getRandomSentence]);

  // Scroll to current character
  useEffect(() => {
    if (currentCharRef.current && sentenceRef.current) {
      const container = sentenceRef.current;
      const currentChar = currentCharRef.current;
      const containerRect = container.getBoundingClientRect();
      const charRect = currentChar.getBoundingClientRect();

      if (charRect.top > containerRect.top + containerRect.height * 0.6) {
        container.scrollTop += charRect.top - containerRect.top - containerRect.height * 0.3;
      }
    }
  }, [userInput]);

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (showResults) return;
    if (isReady && !isRunning) {
      startTest();
    }
    setUserInput(e.target.value);
  };

  const handleKeyDownWrapper = (e: React.KeyboardEvent) => {
    if (showResults) return;
    if (isReady && !isRunning && e.key.length === 1) {
      startTest();
    }
    handleKeyDown(e);
  };

  const handleKeyUpWrapper = (e: React.KeyboardEvent) => {
    if (showResults) return;
    handleKeyUp(e);
  };

  const handleContainerClick = () => {
    inputRef.current?.focus();
  };

  const renderSentence = () => {
    return currentSentence.split('').map((char, index) => {
      let className = 'char';
      const isCurrent = index === userInput.length;
      if (index < userInput.length) {
        className += userInput[index] === char ? ' correct' : ' incorrect';
      } else if (isCurrent) {
        className += ' current';
      }
      return (
        <span
          key={index}
          className={className}
          ref={isCurrent ? currentCharRef : null}
        >
          {char}
        </span>
      );
    });
  };

  const calculateAccuracy = () => {
    if (userInput.length === 0) return 0;
    let correct = 0;
    for (let i = 0; i < userInput.length; i++) {
      if (userInput[i] === currentSentence[i]) {
        correct++;
      }
    }
    return Math.round((correct / userInput.length) * 100);
  };

  const calculateWPM = () => {
    const wordsTyped = userInput.trim().split(/\s+/).length;
    const timeSpent = TEST_DURATION - timeLeft;
    if (timeSpent === 0) return 0;
    return Math.round((wordsTyped / timeSpent) * 60);
  };

  return (
    <div className="typing-test" onClick={handleContainerClick}>
      <div className="test-header">
        <div className="timer">
          <span className={timeLeft <= 5 && isRunning ? 'warning' : ''}>
            {timeLeft}s
          </span>
        </div>
        <div className="mode-indicator">
          {isAuthenticated && <span className="mode training">Training Mode</span>}
          {isIncognito && <span className="mode incognito">Incognito - Identify Mode</span>}
          {!isAuthenticated && !isIncognito && (
            <span className="mode guest">Guest Mode - Login to train</span>
          )}
        </div>
      </div>

      <div className="sentence-display" ref={sentenceRef}>
        {renderSentence()}
      </div>

      <input
        ref={inputRef}
        type="text"
        value={userInput}
        onChange={handleInputChange}
        onKeyDown={handleKeyDownWrapper}
        onKeyUp={handleKeyUpWrapper}
        className="typing-input"
        disabled={showResults}
        autoComplete="off"
        autoCapitalize="off"
        autoCorrect="off"
        spellCheck="false"
        autoFocus
      />

      {isReady && !showResults && (
        <div className="start-hint">Start typing to begin the test...</div>
      )}

      {showResults && (
        <div className="results">
          <h3>Test Complete!</h3>
          <div className="stats">
            <div className="stat">
              <span className="stat-value">{calculateWPM()}</span>
              <span className="stat-label">WPM</span>
            </div>
            <div className="stat">
              <span className="stat-value">{calculateAccuracy()}%</span>
              <span className="stat-label">Accuracy</span>
            </div>
            <div className="stat">
              <span className="stat-value">{eventsRef.current.length}</span>
              <span className="stat-label">Keystrokes</span>
            </div>
          </div>

          {isSubmitting && <p className="submitting">Analyzing typing pattern...</p>}

          {error && <p className="error">{error}</p>}

          {isAuthenticated && !error && !isSubmitting && (
            <p className="success">
              Session #{testCount} recorded! Your typing pattern is being learned.
            </p>
          )}

          {identifyResult && (
            <div className="identify-result">
              {identifyResult.user !== 'Unknown' ? (
                <>
                  <p className="identified">
                    Identified as: <strong>@{identifyResult.user}</strong>
                  </p>
                  <p className="confidence">
                    Confidence: {identifyResult.confidence.toFixed(1)}%
                  </p>
                </>
              ) : (
                <>
                  <p className="not-identified">User not recognized</p>
                  <p className="confidence">
                    Confidence: {identifyResult.confidence.toFixed(1)}%
                  </p>
                </>
              )}
            </div>
          )}

          <button className="start-btn" onClick={resetTest}>
            Try Again
          </button>
        </div>
      )}

      <div className="instructions">
        <p>
          {isAuthenticated
            ? 'Type the sentence above. Your typing pattern will be recorded for training.'
            : isIncognito
            ? 'Type the sentence above. We will try to identify you based on your typing pattern.'
            : 'Login to train the model with your typing patterns, or go incognito to test identification.'}
        </p>
      </div>
    </div>
  );
};

export default TypingTest;
