using TraTech.BpmnInterpreter.Core;

namespace TraTech.BpmnInterpreter.Tests.Core;

public class DataMapTests
{
    [Fact]
    public void Set_WhenKeyAlreadyExists_OverwritesValue()
    {
        var sut = new DataMap();

        sut.Set("key", 1);
        sut.Set("key", 2);

        var value = sut.Get<int>("key");

        Assert.Equal(2, value);
    }

    [Fact]
    public void TrySet_WhenKeyDoesNotExist_ReturnsTrueAndStoresValue()
    {
        var sut = new DataMap();

        var result = sut.TrySet("key", "value");

        Assert.True(result);
        Assert.Equal("value", sut.Get<string>("key"));
    }

    [Fact]
    public void TrySet_WhenKeyExists_ReturnsFalseAndKeepsExistingValue()
    {
        var sut = new DataMap();
        sut.Set("key", "existing");

        var result = sut.TrySet("key", "new");

        Assert.False(result);
        Assert.Equal("existing", sut.Get<string>("key"));
    }

    [Fact]
    public void ContainsKey_WhenKeyExists_ReturnsTrue()
    {
        var sut = new DataMap();
        sut.Set("key", 42);

        var result = sut.ContainsKey("key");

        Assert.True(result);
    }

    [Fact]
    public void ContainsKey_WhenKeyMissing_ReturnsFalse()
    {
        var sut = new DataMap();

        var result = sut.ContainsKey("missing");

        Assert.False(result);
    }

    [Fact]
    public void Get_WhenKeyMissing_ThrowsKeyNotFoundException()
    {
        var sut = new DataMap();

        Action action = () => _ = sut.Get<int>("missing");

        var exception = Assert.Throws<KeyNotFoundException>(action);
        Assert.Contains("missing", exception.Message);
    }

    [Fact]
    public void Get_WhenTypeMismatch_ThrowsKeyNotFoundException()
    {
        var sut = new DataMap();
        sut.Set("key", "value");

        Action action = () => _ = sut.Get<int>("key");

        var exception = Assert.Throws<KeyNotFoundException>(action);
        Assert.Contains("key", exception.Message);
    }

    [Fact]
    public void TryGet_WhenTypeMatches_ReturnsTrueAndValue()
    {
        var sut = new DataMap();
        sut.Set("key", "value");

        var result = sut.TryGet<string>("key", out var value);

        Assert.True(result);
        Assert.Equal("value", value);
    }

    [Fact]
    public void TryGet_WhenTypeMismatch_ReturnsFalseAndDefault()
    {
        var sut = new DataMap();
        sut.Set("key", "value");

        var result = sut.TryGet<int>("key", out var value);

        Assert.False(result);
        Assert.Equal(0, value);
    }

    [Fact]
    public void TryGet_WhenKeyMissing_ReturnsFalseAndDefault()
    {
        var sut = new DataMap();

        var result = sut.TryGet<string>("missing", out var value);

        Assert.False(result);
        Assert.Null(value);
    }
}
