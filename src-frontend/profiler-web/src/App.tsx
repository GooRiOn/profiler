import { BrowserRouter, Routes, Route, Link } from 'react-router-dom';
import { TypingTest } from './pages/TypingTest';

function App() {
  return (
    <BrowserRouter>
      <nav style={{ padding: '10px', background: '#eee' }}>
        <Link to="/train" style={{ marginRight: '10px' }}>Trening (Logowanie)</Link>
        <Link to="/identify">Incognito (Test)</Link>
      </nav>

      <Routes>
        <Route path="/train" element={<TypingTest mode="train" />} />
        <Route path="/identify" element={<TypingTest mode="identify" />} />
        <Route path="/" element={<div style={{padding: 20}}>Wybierz tryb z menu</div>} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;

