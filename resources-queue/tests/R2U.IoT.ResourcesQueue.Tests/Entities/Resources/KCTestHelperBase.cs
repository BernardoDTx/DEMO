using DAE.Authentication.Client.Resource;
using DAE.Authentication.Common.Entities;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;

namespace R2U.IoT.ResourcesQueue.Tests.Entities.Resources;

public abstract class KCTestHelperBase
(
    IResourceManager<KCTestHelperBase> resourceClient
)
{
    protected readonly IResourceManager<KCTestHelperBase> _resourceClient = resourceClient;

    protected async Task<IOperationResult<string>> CreateResourceAsync(Resource resource)
    {
        try
        {
            var opResultCreateResource = await _resourceClient.CreateResourceAsync(resource.Id, resource.Name, resource.DisplayName, resource.Type, resource.Uris, resource.Scopes, resource.ParentId);
            Assert.True(opResultCreateResource.IsSuccess, "Create Resource failed");
            Assert.Equal(resource.Id, opResultCreateResource.Result);

            return opResultCreateResource;
        }
        catch (Exception ex)
        {
            return new OperationResult<string>().AddError(Error.Failure(ex.Message));
        }
    }

    protected async Task<IOperationResult<Resource?>> GetResourceAsync(string resourceId)
    {
        try
        {
            var opResultGetResource = await _resourceClient.GetResourceAsync(resourceId);
            Assert.True(opResultGetResource.IsSuccess, "Get Resource failed");

            return opResultGetResource;
        }
        catch (Exception ex)
        {
            return new OperationResult<Resource?>().AddError(Error.Failure(ex.Message));
        }
    }

    protected async Task<IVoidOperationResult> RollbackResourceKeycloakAsync(string id)
    {
        try
        {
            var opResultDeleteResource = await _resourceClient.DeleteResourceAsync(id);
            Assert.True(opResultDeleteResource.IsSuccess, "Delete Resource failed");

            return opResultDeleteResource;
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
            throw;
        }
    }

    protected async Task<IVoidOperationResult> RollbackResourcesKeycloakAsync(params string[] ids)
    {
        try
        {
            foreach (var resourceId in ids)
            {
                var opResultDeleteResource = await _resourceClient.DeleteResourceAsync(resourceId);
                Assert.True(opResultDeleteResource.IsSuccess, "Delete Resource failed");
            }

            return new VoidOperationResult();
        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
            throw;
        }
    }
}
