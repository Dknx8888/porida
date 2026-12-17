using Microsoft.EntityFrameworkCore;
using Porida.Api.Features.Portfolios;
using Porida.Api.Features.Holdings;
using Porida.Api.Features.Securities;
using Porida.Api.Features.TradingSessions;

namespace Porida.Api.Data;

public class PoridaDbContext(DbContextOptions<PoridaDbContext> options) : DbContext(options)
{
    public DbSet<Portfolio> Portfolios => Set<Portfolio>();
    public DbSet<Holding> Holdings => Set<Holding>();
    public DbSet<Security> Securities => Set<Security>();
    public DbSet<DailyPrice> DailyPrices => Set<DailyPrice>();
    public DbSet<TradingSession> TradingSessions => Set<TradingSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    
        // Tell EF Core what the database looks like
        ConfigurePortfolio(modelBuilder);
        ConfigureHolding(modelBuilder);
        ConfigureSecurity(modelBuilder);
        ConfigureDailyPrice(modelBuilder);
        ConfigureTradingSession(modelBuilder);
    }

    private void ConfigurePortfolio(ModelBuilder modelBuilder)
    {
        var portfolio = modelBuilder.Entity<Portfolio>();

        portfolio.ToTable("portfolio", "public");

        portfolio.HasKey(p => p.Id)
            .HasName("pk_portfolio");

        portfolio.Property(p => p.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        portfolio.Property(p => p.Name)
            .HasColumnName("name")
            .HasColumnType("text")
            .IsRequired();

        portfolio.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        portfolio.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }

    private void ConfigureHolding(ModelBuilder modelBuilder)
    {
        var holding = modelBuilder.Entity<Holding>();
        
        holding.ToTable("holding", "public");
        
        holding.HasKey(p => p.Id)
            .HasName("pk_holding");
        
        holding.Property(p => p.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");

        holding.Property(p => p.PortfolioId)
            .HasColumnName("portfolio_id")
            .HasColumnType("uuid")
            .IsRequired();
        
        holding.HasOne<Portfolio>() // Belongs to one portfolio
            .WithMany() // The portfolio can have many holdings
            .HasForeignKey(h => h.PortfolioId);

        holding.Property(p => p.SecurityId)
            .HasColumnName("security_id")
            .HasColumnType("uuid")
            .IsRequired();

        holding.HasOne<Security>()
            .WithMany()
            .HasForeignKey(h => h.SecurityId)
            .OnDelete(DeleteBehavior.NoAction);
        
        holding.Property(p => p.Shares)
            .HasColumnName("shares")
            .HasColumnType("numeric(20,8)")
            .IsRequired();
    }

    private void ConfigureSecurity(ModelBuilder modelBuilder)
    {
        var security = modelBuilder.Entity<Security>();
        
        security.ToTable("security", "public");
        
        security.HasKey(p => p.Id)
            .HasName("pk_security");
        
        security.Property(p => p.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");
        
        security.Property(p => p.Ticker)
            .HasColumnName("ticker")
            .HasColumnType("text")
            .IsRequired();
        
        security.Property(p => p.Name)
            .HasColumnName("name")
            .HasColumnType("text")
            .IsRequired();

        security.Property(p => p.Sector)
            .HasColumnName("sector")
            .HasColumnType("text");
        
        security.Property(p => p.Currency)
            .HasColumnName("currency")
            .HasColumnType("text")
            .IsRequired();
        
        security.Property(p => p.IsEtf)
            .HasColumnName("is_etf")
            .HasColumnType("boolean");
    }

    private void ConfigureDailyPrice(ModelBuilder modelBuilder)
    {
        var dailyPrice = modelBuilder.Entity<DailyPrice>();
        
        dailyPrice.ToTable("daily_price", "public");
        
        dailyPrice.HasKey(dp => new {dp.SecurityId, dp.Date})
            .HasName("pk_daily_price");

        dailyPrice.Property(dp => dp.SecurityId)
            .HasColumnName("security_id")
            .HasColumnType("uuid")
            .IsRequired();

        dailyPrice.Property(dp => dp.Date)
            .HasColumnName("date")
            .HasColumnType("date")
            .IsRequired();
        
        dailyPrice.Property(dp => dp.Close)
            .HasColumnName("close")
            .HasColumnType("numeric(20,8)")
            .IsRequired();
        
        dailyPrice.Property(dp => dp.AdjustedClose)
            .HasColumnName("adjusted_close")
            .HasColumnType("numeric(20,8)")
            .IsRequired();

        dailyPrice.HasOne<Security>()
            .WithMany()
            .HasForeignKey(dp => dp.SecurityId);
    }

    private void ConfigureTradingSession(ModelBuilder modelBuilder)
    {
        var tradingSession = modelBuilder.Entity<TradingSession>();
        
        tradingSession.ToTable("trading_session", "public");

        tradingSession.HasKey(ts => ts.SessionDate)
            .HasName("pk_trading_session");
        
        tradingSession.Property(ts => ts.SessionDate)
            .HasColumnName("session_date")
            .HasColumnType("date")
            .IsRequired();

        tradingSession.Property(ts => ts.ClosesAtUtc)
            .HasColumnName("closes_at_utc")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
    }
}