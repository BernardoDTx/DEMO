using DTx.Base.Common.OperationResultBase;

namespace R2UT.IoT.Ingestor.Entities.Services.SendRebirthsServices.Interfaces;

public interface ISendRebirthsService
{
    Task<IVoidOperationResult> ExecuteAsync(CancellationToken cancellationToken = default);
}
