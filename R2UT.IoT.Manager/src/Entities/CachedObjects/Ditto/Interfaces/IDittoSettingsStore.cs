using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Ditto.Interfaces;

public interface IDittoSettingsStore
{
    Task<IOperationResult<DittoSettings>> GetDittoSettingsAsync(string key, string path);
}