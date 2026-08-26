using DocumentExtractionOCR.API.Interfaces;

namespace DocumentExtractionOCR.API.Infrastructure.Monitoring
{
    public sealed class SystemResourceMonitor : ISystemResourceMonitor
    {
        private const int NormalParallelism = 2;
        private int _currentParallelism = NormalParallelism;

        public int GetRecommendedParallelism()
        {
            GCMemoryInfo memoryInfo = GC.GetGCMemoryInfo();

            if (memoryInfo.HighMemoryLoadThresholdBytes <= 0)
                return _currentParallelism;

            double load = (double)memoryInfo.MemoryLoadBytes /
                memoryInfo.HighMemoryLoadThresholdBytes;

            if (load >= 0.85)
                _currentParallelism = 1;

            else if (load <= 0.65)
                _currentParallelism = NormalParallelism;

            return _currentParallelism;
        }
    }
}
