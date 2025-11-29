namespace Profiler.Api.abstractions
{
    public interface IModelTrainingService
    {
        /// <summary>
        /// Pobiera dane z bazy, trenuje model FastTree i zapisuje go do pliku .zip.
        /// </summary>
        void TrainAndSaveModel();
    }
}