using ITravelApp.Data.Entities;
using ITravelApp.Data.Models;
using ITravelApp.Data.Models.Bookings.Admin;
using ITravelApp.Data.Models.destination;
using ITravelApp.Data.Models.global;
using ITravelApp.Data.Models.Transfer;
using ITravelApp.Data.Models.trips;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ITravel_App.Services
{
    public interface IAdminService
    {
        #region "Main_setting"
        public  Task<List<currency>> Get_Currencies();
        public Task<List<tbl_language>> Get_Languages();
        public  Task<List<ExchangeRateCls>> GetExchangeRates(string rateDate);
        public Task<CompanySettingCls> Get_CompanySetting(long company_id);
        public ResponseCls SaveExchangeRate(List<exchange_rate> rows);
        #endregion
        public ResponseCls SaveDestinationTypes(DestinationTypesDto row);
        public List<DestinationTypesDto> GetTripTypesByDestination(int destinationId, int CategoryId);
        public ResponseCls SaveMainDestination(destination_main row);
        public ResponseCls SaveDestinationTranslations(destination_translation row);
        public ResponseCls saveDestinationImage(List<destination_img> row);
        public List<DestinationWithTranslations> GetDestinationWithTranslations(DestinationReq req);
        public Task<List<destination_img>> GetImgsByDestination(int? destination_id);
        public Task<List<destination_main>> GetDestination_Mains(bool leaf);
        public ResponseCls UpdateDestinationImage(DestinationImgUpdateReq cls);



        #region trips
        public  Task<List<trip_type>> GetTripTypes();
        public Task<List<child_policy_setting>> GetTrip_ChildPolicy(long? trip_id);
        public ResponseCls SaveTripChildPolicy(ChildPolicyPricesReq row);
        public Task<List<trip_category>> GetTripCategories();
        public Task<List<trip_price>> GetTrip_Prices(long? trip_id);
        public Task<List<TripTranslationGrp>> GetTripTranslationGrp(long? trip_id);
        public ResponseCls SaveMainTrip(trip_main row);
        public ResponseCls SaveTripTranslation(TripTranslationReq row);
        public ResponseCls SaveTripPrices(TripPricesReq row);
        public ResponseCls saveTripImage(List<trip_img> lst);
        public ResponseCls SaveMainFacility(facility_main row);
        public ResponseCls SaveFacilityTranslation(FacilityTranslationReq row);
        public ResponseCls AssignFacilityToTrip(TripFacilityAssignReq row);

        public ResponseCls SaveMainTripPickups(TripsPickupSaveReq row);
        public ResponseCls SaveTripPickupsTranslations(TripsPickupTranslationSaveReq row);

        public Task<List<TripMainCast>> GetTrip_Mains(int destination_id, int trip_type);

        public List<TripsPickupResponseGrp> GetPickupsAllForTrip(PickupsReq req);
        public Task<List<trip_img>> GetImgsByTrip(decimal? trip_id);
        public ResponseCls UpdateTripImage(TripImgUpdateReq trip);

        public List<FacilityWithTranslationGrp> GetFacilityWithTranslation();

        public List<FacilityAllWithSelect> GetFacilityAllWithSelect(long? trip_id);
        public ResponseCls SavePriceDetails(PricesDeatilsReq row);
        public Task<List<trip_prices_detail>> GetTrip_PricesDetails(long? trip_id);
        #endregion

        #region "booking"
        public Task<BookingAll> GetAllBooking(BookingAllReq req);
        #endregion


        #region "transfer"
        public Task<List<transfer_category>> GetTransfer_Categories();
        public ResponseCls SaveTransferCategory(TransferCategorySaveReq row);
        public  Task<List<transfer_img>> GetImgsByTransfer(decimal? category_id);
        public ResponseCls saveTransferImage(List<transfer_img> lst);
        public ResponseCls UpdateTransferImage(TransferImgUpdateReq cls);
        #endregion

    }
}
