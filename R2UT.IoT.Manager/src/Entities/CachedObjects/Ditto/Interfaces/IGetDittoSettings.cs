using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Manager.Entities.CachedObjects.Ditto.Interfaces;

public interface IGetDittoSettings
{
    Task<IOperationResult<DittoSettings>> ExecuteAsync();

    IOperationResult<DittoSettings> Execute();
}