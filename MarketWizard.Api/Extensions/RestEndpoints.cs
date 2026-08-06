using MarketWizard.Application.Features.Portfolios.AddPortfolio;
using MarketWizard.Application.Features.Portfolios.DeletePortfolio;
using MarketWizard.Application.Features.Portfolios.GetPortfolioById;
using MarketWizard.Application.Features.Portfolios.GetPortfolios;
using MarketWizard.Application.Features.Portfolios.UpdatePortfolio;
using MarketWizard.Application.Features.Stocks.GetStockBySymbol;
using MarketWizard.Application.Features.Watchlist.GetWatchlist;
using MediatR;

namespace MarketWizardApi.Extensions;

public static class RestEndpoints
{
  public static void AddRestEndpoints(this WebApplication app)
  {
    app.AddRootEndpoint();
    app.AddWatchlistEndpoints();
    app.AddPortfoliosEndpoints();
    app.AddStocksEndpoints();
  }

  private static void AddRootEndpoint(this WebApplication app)
  {
    app.MapGet("/api", () => "MarketWizard API");
  }

  private static void AddWatchlistEndpoints(this WebApplication app)
  {
    app.MapGet("/api/watchlist",
      async (IMediator mediator, CancellationToken cancellationToken) =>
      {
        var assets = await mediator.Send(new GetWatchlistQuery(), cancellationToken);
        TypedResults.Ok(assets);
      });
  }

  private static void AddPortfoliosEndpoints(this WebApplication app)
  {
    app.MapGet("/api/portfolios/{portfolioId:guid}",
      async (Guid portfolioId, IMediator mediator, CancellationToken cancellationToken) =>
      {
        var portfolio = await mediator.Send(new GetPortfolioByIdQuery() { PortfolioId = portfolioId },
          cancellationToken);

        return portfolio is not null ? Results.Ok(portfolio) : Results.NotFound();
      });

    app.MapGet("/api/portfolios",
      async (IMediator mediator, CancellationToken cancellationToken) =>
      {
        var portolios = await mediator.Send(new GetPortfoliosQuery(), cancellationToken);
        return TypedResults.Ok(portolios);
      });

    app.MapPut("/api/portfolios/{portfolioId:guid}", async (UpdatePortfolioInputDto portfolioInput,
      IMediator mediator, CancellationToken cancellationToken) =>
    {
      await mediator.Send(new UpdatePortfolioCommand(portfolioInput), cancellationToken);
      return TypedResults.NoContent();
    });

    app.MapPost("/api/portfolios", async (AddPortfolioInputDto portfolioInput,
      IMediator mediator, CancellationToken cancellationToken) =>
    {
      var portfolio = await mediator.Send(new AddPortfolioCommand(portfolioInput), cancellationToken);

      return TypedResults.Created($"/api/portfolios/{portfolio.Id}", portfolio);
    });

    app.MapDelete("/api/portfolios/{portfolioId:guid}",
      async (Guid portfolioId, IMediator mediator, CancellationToken cancellationToken) =>
      {
        await mediator.Send(new DeletePortfolioCommand(portfolioId), cancellationToken);
        return TypedResults.NoContent();
      });
  }
  
  private static void AddStocksEndpoints(this WebApplication app)
  {
     app.MapGet("/api/stocks/{stockSymbol}",
      async (string stockSymbol, IMediator mediator, CancellationToken cancellationToken) =>
      {
        var stock = await mediator.Send(new GetStockBySymbolQuery() {Symbol = stockSymbol}, cancellationToken);

        return stock is not null ? Results.Ok(stock) : Results.NotFound();
      });
  }
}