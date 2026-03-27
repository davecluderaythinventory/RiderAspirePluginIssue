using AspireStarter.TestHelpers;

namespace AspireStarter.Tests.Two;

[CollectionDefinition("Application", DisableParallelization = true)]
public class ApplicationCollection : ICollectionFixture<ApplicationFixture>;

[Collection("Application")]
public class ApplicationTests(ApplicationFixture fixture)
{
    [Fact]
    public void PassingTest()
    {
        Assert.NotNull(fixture);
    }
}
