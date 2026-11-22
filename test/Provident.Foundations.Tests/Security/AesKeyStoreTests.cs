using Provident.Foundations.Security;

namespace Provident.Foundations.Tests.Security;

public class AesKeyStoreTests
{
    [Fact]
    public void CreateTest()
    {
        AesKeyStore store = new();
        store.Dispose();
    }
    [Fact]
    public void CreateTestKeyIVData()
    {
        byte[] key = GetRandomBytes(32);
        byte[] iv = GetRandomBytes(16);

        AesKeyStore? store = new(key, iv);
        Assert.NotNull(store);

        Assert.Equal(key, store.Key);
        Assert.Equal(iv, store.IV);

        store.Dispose();
    }
    [Fact]
    public void CreateTestCombinedKeyIVData()
    {
        byte[] key = GetRandomBytes(32);
        byte[] iv = GetRandomBytes(16);
        byte[] combined = new byte[48];

        Array.Copy(key, 0, combined, 0, 32);
        Array.Copy(iv, 0, combined, 32, 16);

        AesKeyStore? store = new(combined);
        Assert.NotNull(store);

        Assert.Equal(key, store.Key);
        Assert.Equal(iv, store.IV);

        store.Dispose();
    }
    [Fact]
    public void DisposeSafetyTest()
    {
        AesKeyStore store = new();
        store.Dispose();
        store.Dispose();
        store.Dispose();
        store.Dispose();
        store.Dispose();

        store.ClearKeyMemory();
        store.Dispose();

    }

    [Fact]
    public void SetIVTest()
    {
        AesKeyStore store = new();

        byte[] iv = GetRandomBytes(16);
        store.IV = iv;

        store.Dispose();
    }
    [Fact]
    public void SetIVBadDataMinTest()
    {
        AesKeyStore store = new();

        byte[] iv = GetRandomBytes(15);
        store.IV = iv;

        iv = GetRandomBytes(0);
        store.IV = iv;

        store.Dispose();
    }
    [Fact]
    public void SetIVBadDataMaxTest()
    {
        AesKeyStore store = new();

        byte[] iv = GetRandomBytes(17);
        store.IV = iv;

        iv = GetRandomBytes(256);
        store.IV = iv;

        store.Dispose();
    }
    [Fact]
    public void SetKeyNullTest()
    {
        AesKeyStore store = new()
        {
            Key = null
        };

        store.Dispose();
    }


    [Fact]
    public void SetKeyTest()
    {
        AesKeyStore store = new();

        byte[] key = GetRandomBytes(32);
        store.Key = key;

        store.Dispose();
    }
    [Fact]
    public void SetKeyBadDataMinTest()
    {
        AesKeyStore store = new();

        byte[] key = GetRandomBytes(15);
        store.IV = key;

        key = GetRandomBytes(0);
        store.IV = key;

        store.Dispose();
    }
    [Fact]
    public void SetKeyBadDataMaxTest()
    {
        AesKeyStore store = new();

        byte[] key = GetRandomBytes(17);
        store.IV = key;

        key = GetRandomBytes(256);
        store.IV = key;

        store.Dispose();
    }
    [Fact]
    public void SetIVNullTest()
    {
        AesKeyStore store = new()
        {
            IV = null
        };

        store.Dispose();
    }

    [Fact]
    public void GetIVTest()
    {
        AesKeyStore store = new()
        {
            IV = GetRandomBytes(16)
        };

        byte[]? iv = store.IV;

        Assert.NotNull(iv);
        Assert.Equal(16, iv.Length);
        store.Dispose();
    }

    [Fact]
    public void GetKeyTest()
    {
        AesKeyStore store = new()
        {
            Key = GetRandomBytes(32)
        };

        byte[]? key = store.Key;

        Assert.NotNull(key);
        Assert.Equal(32, key.Length);
        store.Dispose();
    }
    [Fact]
    public void GetKeyNullTest()
    {
        AesKeyStore store = new()
        {
            Key = null
        };

        byte[]? key = store.Key;

        Assert.Null(key);
        store.Dispose();
    }
    [Fact]
    public void GetIVNullTest()
    {
        AesKeyStore store = new()
        {
            IV = null
        };

        byte[]? iv = store.IV;

        Assert.Null(iv);
        store.Dispose();
    }

    [Fact]
    public void CloneTest()
    {
        byte[] key = GetRandomBytes(32);
        byte[] iv = GetRandomBytes(16);
        AesKeyStore? storeA = new(key, iv);

        AesKeyStore? storeB = storeA.Clone();
        Assert.NotNull(storeB);

        storeA.Dispose();
        storeA = null;

        Assert.Equal(key, storeB.Key);
        Assert.Equal(iv, storeB.IV);


        storeB.Dispose();
    }
    [Fact]
    public void CloneTestNoKeyData()
    {
        AesKeyStore? storeA = new();
        AesKeyStore? storeB = storeA.Clone();
        Assert.NotNull(storeB);

        Assert.Equal(storeA.Key, storeB.Key);
        Assert.Equal(storeA.IV, storeB.IV);

        storeA.Dispose();
        storeB.Dispose();
    }

    [Fact]
    public void GetKeyDataTest()
    {
        AesKeyStore? store = new()
        {
            Key = GetRandomBytes(32),
            IV = GetRandomBytes(16)
        };

        byte[]? data = store.ConcatenateKeyIVData();
        Assert.NotNull(data);
        Assert.Equal(48, data.Length);
        store.Dispose();
    }
    private static byte[] GetRandomBytes(int length)
    {
        byte[] data = new byte[length];
        Random.Shared.NextBytes(data);
        return data;
    }

}
