using MarketWizard.Contracts.Domain;
using MarketWizard.Contracts.Infra;

namespace MarketWizard.Application.Features.Watchlist.GetWatchlist;

public class AssetDto
{
    public Guid Id { get; set; }
    
    public string Symbol { get; set; }
    
    public string Name { get; set; }
    
    public string? Description { get; set; }
    
    public AssetType? Type { get; set; }
    
    public double? LastPrice { get; set; }
    
    public StockQuoteDto? Quote { get; set; }
}