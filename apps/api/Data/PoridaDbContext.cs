using Microsoft.EntityFrameworkCore;
using Porida.Api.Features.Portfolios;
using Porida.Api.Features.Holdings;
using Porida.Api.Features.Securities;
using Porida.Api.Features.TradingCalendar;
using Porida.Api.Features.GuestSessions;

namespace Porida.Api.Data;


public class PoridaDbContext(DbContextOptions<PoridaDbContext> options) : DbContext(options)
{
    public DbSet<GuestSession> GuestSessions => Set<GuestSession>();
    public DbSet<Portfolio> Portfolios => Set<Portfolio>();
    public DbSet<Holding> Holdings => Set<Holding>();
    public DbSet<Security> Securities => Set<Security>();
    public DbSet<DailyPrice> DailyPrices => Set<DailyPrice>();
    public DbSet<TradingSession> TradingSessions => Set<TradingSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    
        // Tell EF Core what the database looks like
        ConfigureGuestSession(modelBuilder);
        ConfigurePortfolio(modelBuilder);
        ConfigureHolding(modelBuilder);
        ConfigureSecurity(modelBuilder);
        ConfigureDailyPrice(modelBuilder);
        ConfigureTradingSession(modelBuilder);
    }
    
    private void ConfigureGuestSession(ModelBuilder modelBuilder)
    {
        var guestSession = modelBuilder.Entity<GuestSession>();

        guestSession.ToTable("guest_session", "public", table =>
        {
            table.HasCheckConstraint(
                "ck_guest_session_expiration_after_creation",
                "expires_at > created_at");
        });

        guestSession.HasKey(gs => gs.Id)
            .HasName("pk_guest_session");

        guestSession.HasIndex(gs => gs.ExpiresAt)
            .HasDatabaseName("ix_guest_session_expires_at");
        
        guestSession.Property(gs => gs.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");
        
        guestSession.Property(gs => gs.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        guestSession.Property(gs => gs.ExpiresAt)
            .HasColumnName("expires_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
    }

    private void ConfigurePortfolio(ModelBuilder modelBuilder)
    {
        var portfolio = modelBuilder.Entity<Portfolio>();

        portfolio.ToTable("portfolio", "public", table =>
        {
            table.HasCheckConstraint(
                "ck_portfolio_name_not_blank",
                "btrim(name) <> ''");
        });

        portfolio.HasKey(p => p.Id)
            .HasName("pk_portfolio");
        
        portfolio.HasIndex(p => p.GuestSessionId)
            .HasDatabaseName("ix_portfolio_guest_session_id");

        portfolio.Property(p => p.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .HasDefaultValueSql("gen_random_uuid()");
        
        portfolio.Property(p => p.GuestSessionId)
            .HasColumnName("guest_session_id")
            .HasColumnType("uuid")
            .IsRequired();
        
        portfolio.HasOne<GuestSession>()
            .WithMany()
            .HasForeignKey(p => p.GuestSessionId)
            .HasConstraintName("fk_portfolio_guest_session")
            .OnDelete(DeleteBehavior.Cascade);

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
        
        holding.ToTable("holding", "public", table =>
        {
            table.HasCheckConstraint(
                "ck_holding_shares_positive",
                "shares > 0");
        });
        
        holding.HasKey(p => p.Id)
            .HasName("pk_holding");
        
        // Better than HasAlternateKey() since this allows modification.
        holding.HasIndex(h => new { h.PortfolioId, h.SecurityId })
            .IsUnique()
            .HasDatabaseName("uq_holding_portfolio_security");
        
        holding.HasIndex(h => h.SecurityId)
            .HasDatabaseName("ix_holding_security_id");
        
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
            .HasForeignKey(h => h.PortfolioId)
            .HasConstraintName("fk_holding_portfolio")
            .OnDelete(DeleteBehavior.Cascade);

        holding.Property(p => p.SecurityId)
            .HasColumnName("security_id")
            .HasColumnType("uuid")
            .IsRequired();

        holding.HasOne<Security>()
            .WithMany()
            .HasForeignKey(h => h.SecurityId)
            .HasConstraintName("fk_holding_security")
            .OnDelete(DeleteBehavior.NoAction);
        
        holding.Property(p => p.Shares)
            .HasColumnName("shares")
            .HasColumnType("numeric(20,8)")
            .IsRequired();
    }

    private void ConfigureSecurity(ModelBuilder modelBuilder)
    {
        var security = modelBuilder.Entity<Security>();
        
        security.ToTable("security", "public", table =>
        {
            table.HasCheckConstraint(
                "ck_security_currency_usd",
                "currency = 'USD'");
            
            table.HasCheckConstraint(
                "ck_security_name_not_blank",
                "btrim(name) <> ''");

            table.HasCheckConstraint(
                "ck_security_sector_not_blank",
                "btrim(sector) <> ''");

            table.HasCheckConstraint(
                "ck_security_ticker_normalized",
                "ticker <> '' AND ticker = upper(btrim(ticker))");
        });
        
        security.HasKey(p => p.Id)
            .HasName("pk_security");
        
        security.HasIndex(s => s.Ticker)
            .IsUnique()
            .HasDatabaseName("uq_security_ticker");
        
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
        
        dailyPrice.ToTable("daily_price", "public", table =>
        {
            table.HasCheckConstraint(
                "ck_daily_price_adjusted_close_positive",
                "adjusted_close > 0");

            table.HasCheckConstraint(
                "ck_daily_price_close_positive",
                "close > 0");
        });
        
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
            .HasForeignKey(dp => dp.SecurityId)
            .HasConstraintName("fk_daily_price_security");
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