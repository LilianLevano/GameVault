namespace GameVault.Models
{
    /// <summary>
    /// A price offer for a game in a store, coming from CheapShark
    /// Not stored in the DB: deals are always fetched live 
    /// </summary>
    public record DealDto(
        string DealId,
        string StoreName,
        string Title,
        decimal SalePrice,
        decimal NormalPrice,
        decimal SavingsPercent,
        string DealUrl);
}
