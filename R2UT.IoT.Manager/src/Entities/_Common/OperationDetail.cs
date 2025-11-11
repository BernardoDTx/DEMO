using R2UT.IoT.Manager.Entities.Handlers.Enums;

namespace R2UT.IoT.Manager.Entities.Common;

public record OperationDetail(SearchOperationPredicate OperationType, string KeyReference, string Value);