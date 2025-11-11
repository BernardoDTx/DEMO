using DAE.Authentication.Client.Resource;
using DAE.Authentication.Client.User;
using DAE.Authentication.Client.UserManager;
using DAE.Authentication.Common.Entities;
using DAE.IoT.Integration.Tests.Configs;
using DTx.Base.Common.ErrorHandler;
using DTx.Base.Common.OperationResultBase;

namespace DAE.IoT.Integration.Tests.Entities.Resources;

public abstract class KCTestHelperBase
(
    RegularUserConfig regularUserConfig,
    IUserPermissionManager<KCTestHelperBase> userPermissionManager,  
    IUserManager<UserManagerClient> userManager,
    IResourceManager<KCTestHelperBase> resourceClient
)
{
    protected readonly IResourceManager<KCTestHelperBase> _resourceClient = resourceClient;
    protected readonly RegularUserConfig _regularUserConfig = regularUserConfig;
    protected readonly IUserPermissionManager<KCTestHelperBase> _userPermissionClient = userPermissionManager;
    protected readonly IUserManager<UserManagerClient> _userManager = userManager;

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

    protected async Task<IOperationResult<User?>> GetUserAsync(string username)
    {
        try
        {
            var response = await _userManager.GetUsersAsync(search: _regularUserConfig.Username);
            Assert.True(response.IsSuccess, "Get User failed");

            User getUser = response.Result!.PageData[0];
            Assert.NotNull(getUser);
            Assert.Equal(username, getUser.Name);

            return new OperationResult<User?>().SetValue(getUser);

        }
        catch (Exception ex)
        {
            Assert.Fail(ex.Message);
            return new OperationResult<User?>().AddError(Error.Failure(ex.Message));
        }
    }

    protected async Task AddScopeToUserAndAssertAsync(string UserId, string ScopeToAdd, string ResourceId)
    {
        var givePermissionAddScopeToUserResult = await _userPermissionClient.AddScopePermissionToUserAsync(UserId, ScopeToAdd, ResourceId);
        Assert.True(givePermissionAddScopeToUserResult.IsSuccess, $"Give Permission AddScope {ScopeToAdd} To User with Id {UserId} in resource with id {ResourceId} failed");
    }

    protected async Task RemoveScopeToUserAndAssertAsync(string UserId, string ScopeToRemove, string ResourceId)
    {
        await _userPermissionClient.DeleteScopePermissionFromUserAsync(UserId, ScopeToRemove, ResourceId);
    }
}