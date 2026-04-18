namespace Domain.Products.Entities;

public class Sku
{
    public string Code { get; init; }

    public Sku(string code)
    {
        AssertValid(code);
        Code = code;
    }

    public static void AssertValid(string code)
    {
        if (string.IsNullOrEmpty(code) || code.Length < 5)
            throw new DomainException("Invalid SKU code.");
    }
}