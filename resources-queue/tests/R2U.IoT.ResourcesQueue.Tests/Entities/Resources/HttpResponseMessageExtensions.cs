using System.Net;

namespace R2U.IoT.ResourcesQueue.Tests.Entities.Resources;

public static class HttpResponseMessageExtensions
{
    public static void ShouldBe202Accepted(this HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }
}
