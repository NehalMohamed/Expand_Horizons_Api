using System;
using System.Collections.Generic;
using ITravelApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ITravelApp.Data.Data;

public partial class horizon_client_dbContext : DbContext
{
    public horizon_client_dbContext()
    {
    }

    public horizon_client_dbContext(DbContextOptions<horizon_client_dbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DestinationTripType> DestinationTripTypes { get; set; }

    public virtual DbSet<booking_extra> booking_extras { get; set; }

    public virtual DbSet<bookingwithdetail> bookingwithdetails { get; set; }

    public virtual DbSet<child_policy_setting> child_policy_settings { get; set; }

    public virtual DbSet<client_Profile> client_Profiles { get; set; }

    public virtual DbSet<client_image> client_images { get; set; }

    public virtual DbSet<client_notification_setting> client_notification_settings { get; set; }

    public virtual DbSet<company_setting> company_settings { get; set; }

    public virtual DbSet<currency> currencies { get; set; }

    public virtual DbSet<destination_img> destination_imgs { get; set; }

    public virtual DbSet<destination_main> destination_mains { get; set; }

    public virtual DbSet<destination_translation> destination_translations { get; set; }

    public virtual DbSet<destinationwithdetail> destinationwithdetails { get; set; }

    public virtual DbSet<destinationwithtriptype> destinationwithtriptypes { get; set; }

    public virtual DbSet<exchange_rate> exchange_rates { get; set; }

    public virtual DbSet<facility_main> facility_mains { get; set; }

    public virtual DbSet<facility_translation> facility_translations { get; set; }

    public virtual DbSet<newsletter_subscriber> newsletter_subscribers { get; set; }

    public virtual DbSet<tbl_language> tbl_languages { get; set; }

    public virtual DbSet<tbl_review> tbl_reviews { get; set; }

    public virtual DbSet<transfer_category> transfer_categories { get; set; }

    public virtual DbSet<transfer_img> transfer_imgs { get; set; }

    public virtual DbSet<trip_category> trip_categories { get; set; }

    public virtual DbSet<trip_facility> trip_facilities { get; set; }

    public virtual DbSet<trip_img> trip_imgs { get; set; }

    public virtual DbSet<trip_main> trip_mains { get; set; }

    public virtual DbSet<trip_pickups_main> trip_pickups_mains { get; set; }

    public virtual DbSet<trip_pickups_translation> trip_pickups_translations { get; set; }

    public virtual DbSet<trip_price> trip_prices { get; set; }

    public virtual DbSet<trip_prices_detail> trip_prices_details { get; set; }

    public virtual DbSet<trip_translation> trip_translations { get; set; }

    public virtual DbSet<trip_type> trip_types { get; set; }

    public virtual DbSet<trips_booking> trips_bookings { get; set; }

    public virtual DbSet<trips_wishlist> trips_wishlists { get; set; }

    public virtual DbSet<tripwithdetail> tripwithdetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost:5432;Database=horizon_client_db;Username=postgres;Password=Berlin2020");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DestinationTripType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("DestinationTripTypes_pkey");

            entity.HasIndex(e => new { e.DestinationId, e.TripCategoryId, e.TripTypeId }, "UQ_DestinationTripTypes").IsUnique();

            entity.Property(e => e.DisplayOrder).HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<booking_extra>(entity =>
        {
            entity.HasKey(e => e.id).HasName("booking_extra_pkey");

            entity.ToTable("booking_extra");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(50);
            entity.Property(e => e.extra_price).HasDefaultValueSql("0");
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<bookingwithdetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("bookingwithdetails");

            entity.Property(e => e.booking_code).HasMaxLength(50);
            entity.Property(e => e.booking_code_auto).HasMaxLength(20);
            entity.Property(e => e.booking_date).HasColumnType("timestamp without time zone");
            entity.Property(e => e.child_ages).HasMaxLength(50);
            entity.Property(e => e.client_email).HasMaxLength(100);
            entity.Property(e => e.client_id).HasMaxLength(100);
            entity.Property(e => e.client_nationality).HasMaxLength(50);
            entity.Property(e => e.client_phone).HasMaxLength(50);
            entity.Property(e => e.currency_code).HasMaxLength(20);
            entity.Property(e => e.drop_lat).HasMaxLength(50);
            entity.Property(e => e.drop_long).HasMaxLength(50);
            entity.Property(e => e.gift_code).HasMaxLength(50);
            entity.Property(e => e.lang_code).HasMaxLength(5);
            entity.Property(e => e.pickup_lat).HasMaxLength(50);
            entity.Property(e => e.pickup_long).HasMaxLength(50);
            entity.Property(e => e.pickup_time).HasMaxLength(20);
            entity.Property(e => e.trip_code).HasMaxLength(20);
            entity.Property(e => e.trip_code_auto).HasMaxLength(20);
            entity.Property(e => e.trip_date).HasColumnType("timestamp without time zone");
            entity.Property(e => e.trip_return_date).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<child_policy_setting>(entity =>
        {
            entity.HasKey(e => e.policy_id).HasName("child_policy_setting_pkey");

            entity.ToTable("child_policy_setting");

            entity.Property(e => e.code_auto).HasMaxLength(20);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(50);
            entity.Property(e => e.currency_code).HasMaxLength(20);
            entity.Property(e => e.pricing_type).HasComment("1 =Free\n2=% of Adult Price\n3=Fixed Amount");
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<client_Profile>(entity =>
        {
            entity.HasKey(e => e.profile_id).HasName("client_Profile_pkey");

            entity.ToTable("client_Profile");

            entity.Property(e => e.client_email).HasMaxLength(50);
            entity.Property(e => e.client_first_name).HasMaxLength(50);
            entity.Property(e => e.client_id).HasColumnType("character varying");
            entity.Property(e => e.client_last_name).HasMaxLength(50);
            entity.Property(e => e.client_name).HasMaxLength(50);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.gender).HasMaxLength(50);
            entity.Property(e => e.lang).HasMaxLength(20);
            entity.Property(e => e.nation).HasMaxLength(50);
            entity.Property(e => e.pay_code).HasMaxLength(20);
            entity.Property(e => e.phone_number).HasMaxLength(50);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<client_image>(entity =>
        {
            entity.HasKey(e => e.id).HasName("client_images_pkey");

            entity.Property(e => e.client_id).HasColumnType("character varying");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.img_name).HasMaxLength(50);
            entity.Property(e => e.img_path).HasMaxLength(100);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<client_notification_setting>(entity =>
        {
            entity.HasKey(e => e.id).HasName("client_notification_setting_pkey");

            entity.ToTable("client_notification_setting");

            entity.Property(e => e.client_id).HasMaxLength(100);
        });

        modelBuilder.Entity<company_setting>(entity =>
        {
            entity.HasKey(e => e.id).HasName("company_settings_pkey");

            entity.Property(e => e.base_currency_code).HasMaxLength(20);
            entity.Property(e => e.city).HasMaxLength(100);
            entity.Property(e => e.commercial_registration).HasMaxLength(100);
            entity.Property(e => e.company_name).HasMaxLength(200);
            entity.Property(e => e.country).HasMaxLength(100);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.email).HasMaxLength(255);
            entity.Property(e => e.phone).HasMaxLength(50);
            entity.Property(e => e.tax_number).HasMaxLength(100);
            entity.Property(e => e.trade_name).HasMaxLength(200);
            entity.Property(e => e.updated_at).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.base_currency).WithMany(p => p.company_settings)
                .HasForeignKey(d => d.base_currency_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_company_base_currency");
        });

        modelBuilder.Entity<currency>(entity =>
        {
            entity.HasKey(e => e.id).HasName("currencies_pkey");

            entity.HasIndex(e => e.currency_code, "currencies_code_key").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.currency_code).HasMaxLength(3);
            entity.Property(e => e.currency_name).HasMaxLength(100);
            entity.Property(e => e.currency_symbol).HasMaxLength(10);
            entity.Property(e => e.is_active).HasDefaultValue(true);
        });

        modelBuilder.Entity<destination_img>(entity =>
        {
            entity.HasKey(e => e.id).HasName("destination_imgs_pkey");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<destination_main>(entity =>
        {
            entity.HasKey(e => e.id).HasName("destination_main_pkey");

            entity.ToTable("destination_main");

            entity.Property(e => e.country_code).HasMaxLength(20);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.dest_code).HasMaxLength(20);
            entity.Property(e => e.order).HasDefaultValue(0);
            entity.Property(e => e.parent_id).HasDefaultValue(0);
            entity.Property(e => e.route).HasMaxLength(100);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<destination_translation>(entity =>
        {
            entity.HasKey(e => e.id).HasName("destination_translations_pkey");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.dest_name).HasMaxLength(50);
            entity.Property(e => e.lang_code).HasMaxLength(20);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<destinationwithdetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("destinationwithdetails");

            entity.Property(e => e.country_code).HasMaxLength(20);
            entity.Property(e => e.dest_code).HasMaxLength(20);
            entity.Property(e => e.dest_name).HasMaxLength(50);
            entity.Property(e => e.lang_code).HasMaxLength(20);
            entity.Property(e => e.route).HasMaxLength(100);
        });

        modelBuilder.Entity<destinationwithtriptype>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("destinationwithtriptype");

            entity.Property(e => e.country_code).HasMaxLength(20);
            entity.Property(e => e.dest_code).HasMaxLength(20);
            entity.Property(e => e.dest_name).HasMaxLength(50);
            entity.Property(e => e.lang_code).HasMaxLength(20);
            entity.Property(e => e.route).HasMaxLength(100);
            entity.Property(e => e.type_code).HasColumnType("character varying");
            entity.Property(e => e.type_name).HasColumnType("character varying");
        });

        modelBuilder.Entity<exchange_rate>(entity =>
        {
            entity.HasKey(e => e.id).HasName("exchange_rates_pkey");

            entity.HasIndex(e => new { e.currency_id, e.effective_date }, "uq_exchange_rates").IsUnique();

            entity.Property(e => e.id).HasDefaultValueSql("nextval('exchange_rates_id_seq1'::regclass)");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.currency_code).HasMaxLength(20);
            entity.Property(e => e.rate).HasPrecision(18, 6);

            entity.HasOne(d => d.currency).WithMany(p => p.exchange_rates)
                .HasForeignKey(d => d.currency_id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_exchange_rates_currency");
        });

        modelBuilder.Entity<facility_main>(entity =>
        {
            entity.HasKey(e => e.id).HasName("facility_main_pkey");

            entity.ToTable("facility_main");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.currency_code).HasMaxLength(20);
            entity.Property(e => e.extra_price).HasDefaultValueSql("0");
            entity.Property(e => e.facility_code).HasMaxLength(20);
            entity.Property(e => e.facility_default_name).HasMaxLength(50);
            entity.Property(e => e.is_obligatory).HasDefaultValue(false);
            entity.Property(e => e.pricing_type)
                .HasDefaultValue((short)1)
                .HasComment("1 = per pax\n2= per unit");
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<facility_translation>(entity =>
        {
            entity.HasKey(e => e.id).HasName("facility_translations_pkey");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.lang_code).HasMaxLength(5);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<newsletter_subscriber>(entity =>
        {
            entity.HasKey(e => e.id).HasName("newsletter_subscribers_pkey");

            entity.HasIndex(e => e.client_email, "newsletter_subscribers_client_email_key").IsUnique();

            entity.Property(e => e.client_email).HasMaxLength(255);
            entity.Property(e => e.client_id).HasMaxLength(100);
            entity.Property(e => e.client_name).HasMaxLength(100);
            entity.Property(e => e.is_confirmed).HasDefaultValue(false);
            entity.Property(e => e.language_code).HasMaxLength(10);
            entity.Property(e => e.subscribed_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<tbl_language>(entity =>
        {
            entity.HasKey(e => e.id).HasName("tbl_languages_pkey");

            entity.Property(e => e.lang_code).HasMaxLength(5);
            entity.Property(e => e.lang_flag).HasMaxLength(100);
            entity.Property(e => e.lang_name).HasMaxLength(20);
        });

        modelBuilder.Entity<tbl_review>(entity =>
        {
            entity.HasKey(e => e.id).HasName("tbl_reviews_pkey");

            entity.Property(e => e.client_id).HasMaxLength(100);
            entity.Property(e => e.entry_date).HasColumnType("timestamp without time zone");
            entity.Property(e => e.review_title).HasMaxLength(100);
            entity.Property(e => e.trip_type).HasComment("1 = exercusion trip\n2 = transfer trip");
        });

        modelBuilder.Entity<transfer_category>(entity =>
        {
            entity.HasKey(e => e.id).HasName("transfer_category_pkey");

            entity.ToTable("transfer_category");

            entity.Property(e => e.category_code).HasMaxLength(20);
            entity.Property(e => e.category_name).HasMaxLength(100);
            entity.Property(e => e.child_price).HasDefaultValueSql("0");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.currency_code).HasMaxLength(20);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<transfer_img>(entity =>
        {
            entity.HasKey(e => e.id).HasName("transfer_imgs_pkey");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<trip_category>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_categories_pkey");

            entity.ToTable("trip_category");

            entity.Property(e => e.id).HasDefaultValueSql("nextval('trip_categories_id_seq'::regclass)");
            entity.Property(e => e.category_code).HasMaxLength(50);
            entity.Property(e => e.category_name).HasMaxLength(100);
        });

        modelBuilder.Entity<trip_facility>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_facility_pkey");

            entity.ToTable("trip_facility");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.trip_type).HasDefaultValue(0);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<trip_img>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_imgs_pkey");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.img_order).HasDefaultValue(0);
            entity.Property(e => e.trip_type).HasDefaultValue(0);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<trip_main>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_main_pkey");

            entity.ToTable("trip_main");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.pickup).HasMaxLength(20);
            entity.Property(e => e.release_days).HasDefaultValue(1);
            entity.Property(e => e.route).HasMaxLength(100);
            entity.Property(e => e.transfer_category_id).HasDefaultValue(0);
            entity.Property(e => e.trip_cat).HasDefaultValue(0);
            entity.Property(e => e.trip_code).HasMaxLength(20);
            entity.Property(e => e.trip_code_auto).HasMaxLength(20);
            entity.Property(e => e.trip_duration).HasMaxLength(20);
            entity.Property(e => e.trip_order).HasDefaultValue(0);
            entity.Property(e => e.trip_type).HasDefaultValue(1);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<trip_pickups_main>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_pickups_main_pkey");

            entity.ToTable("trip_pickups_main");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.duration).HasMaxLength(20);
            entity.Property(e => e.pickup_code).HasMaxLength(50);
            entity.Property(e => e.pickup_default_name).HasMaxLength(100);
            entity.Property(e => e.trip_type).HasComment("1 = exercusion trip\n2 = transfer trip");
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<trip_pickups_translation>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_pickups_translations_pkey");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.lang_code).HasMaxLength(5);
            entity.Property(e => e.pickup_name).HasMaxLength(100);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<trip_price>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_prices_pkey");

            entity.Property(e => e.child_price).HasDefaultValueSql("0");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.currency_code).HasMaxLength(5);
            entity.Property(e => e.pax_from).HasDefaultValue(0);
            entity.Property(e => e.pax_to).HasDefaultValue(0);
            entity.Property(e => e.pricing_model)
                .HasMaxLength(50)
                .HasComment("Standard\nOptions");
            entity.Property(e => e.pricing_type)
                .HasDefaultValue((short)1)
                .HasComment("1 = per pax\n2 = per unit");
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<trip_prices_detail>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_prices_details_pkey");

            entity.Property(e => e.currency_code).HasMaxLength(20);
            entity.Property(e => e.max_pax).HasDefaultValue(1);
            entity.Property(e => e.min_pax).HasDefaultValue(1);
            entity.Property(e => e.pricing_type).HasDefaultValue(1);
        });

        modelBuilder.Entity<trip_translation>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_translations_pkey");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.lang_code).HasMaxLength(5);
            entity.Property(e => e.updated_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<trip_type>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trip_types_pkey");

            entity.Property(e => e.id).ValueGeneratedNever();
            entity.Property(e => e.type_code)
                .HasDefaultValueSql("20")
                .HasColumnType("character varying");
            entity.Property(e => e.type_name)
                .HasDefaultValueSql("50")
                .HasColumnType("character varying");
        });

        modelBuilder.Entity<trips_booking>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trips_booking_pkey");

            entity.ToTable("trips_booking");

            entity.Property(e => e.booking_code).HasMaxLength(50);
            entity.Property(e => e.booking_code_auto).HasMaxLength(20);
            entity.Property(e => e.booking_date).HasColumnType("timestamp without time zone");
            entity.Property(e => e.booking_status).HasComment("1 = requested\n2 = confirmed\n3 = canceled");
            entity.Property(e => e.child_ages).HasMaxLength(50);
            entity.Property(e => e.childs_price).HasDefaultValueSql("0");
            entity.Property(e => e.client_email).HasMaxLength(100);
            entity.Property(e => e.client_id).HasMaxLength(100);
            entity.Property(e => e.client_nationality).HasMaxLength(50);
            entity.Property(e => e.client_phone).HasMaxLength(50);
            entity.Property(e => e.currency_code).HasMaxLength(20);
            entity.Property(e => e.drop_lat).HasMaxLength(50);
            entity.Property(e => e.drop_long).HasMaxLength(50);
            entity.Property(e => e.gift_code).HasMaxLength(50);
            entity.Property(e => e.is_two_way).HasDefaultValue(false);
            entity.Property(e => e.pickup_lat).HasMaxLength(50);
            entity.Property(e => e.pickup_long).HasMaxLength(50);
            entity.Property(e => e.pickup_time).HasMaxLength(20);
            entity.Property(e => e.price_detail_id).HasDefaultValue(0);
            entity.Property(e => e.pricing_type).HasDefaultValue((short)1);
            entity.Property(e => e.route_distance).HasDefaultValueSql("0");
            entity.Property(e => e.route_price).HasDefaultValueSql("0");
            entity.Property(e => e.total_extra_price).HasDefaultValueSql("0");
            entity.Property(e => e.trip_code).HasMaxLength(20);
            entity.Property(e => e.trip_date).HasColumnType("timestamp without time zone");
            entity.Property(e => e.trip_return_date).HasColumnType("timestamp without time zone");
            entity.Property(e => e.unit_count).HasDefaultValue(0);
            entity.Property(e => e.unit_price).HasDefaultValueSql("0");
            entity.Property(e => e.vehicle_id).HasDefaultValue(0);
        });

        modelBuilder.Entity<trips_wishlist>(entity =>
        {
            entity.HasKey(e => e.id).HasName("trips_wishlist_pkey");

            entity.ToTable("trips_wishlist");

            entity.Property(e => e.client_id).HasColumnType("character varying");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.trip_type).HasComment("1 = exercusion trip\n2 = transfer trip");
        });

        modelBuilder.Entity<tripwithdetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("tripwithdetails");

            entity.Property(e => e.country_code).HasMaxLength(20);
            entity.Property(e => e.dest_code).HasMaxLength(20);
            entity.Property(e => e.dest_route).HasMaxLength(100);
            entity.Property(e => e.lang_code).HasMaxLength(5);
            entity.Property(e => e.pickup).HasMaxLength(20);
            entity.Property(e => e.route).HasMaxLength(100);
            entity.Property(e => e.trip_category_code).HasMaxLength(50);
            entity.Property(e => e.trip_category_name).HasMaxLength(100);
            entity.Property(e => e.trip_code).HasMaxLength(20);
            entity.Property(e => e.trip_code_auto).HasMaxLength(20);
            entity.Property(e => e.trip_duration).HasMaxLength(20);
            entity.Property(e => e.trip_type_name).HasColumnType("character varying");
        });
        modelBuilder.HasSequence("company_settings_id_seq");
        modelBuilder.HasSequence("currencies_id_seq");
        modelBuilder.HasSequence("DestinationTripTypes_Id_seq");
        modelBuilder.HasSequence("exchange_rates_id_seq");
        modelBuilder.HasSequence("transfer_imgs_id_seq");
        modelBuilder.HasSequence("trip_prices_details_id_seq");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
