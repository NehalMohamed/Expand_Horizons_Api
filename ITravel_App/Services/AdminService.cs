using ITravelApp.Data;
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
    public class AdminService : IAdminService
    {
        private AdminDAO _adminDAO;

        public AdminService(AdminDAO adminDAO)
        {
            _adminDAO = adminDAO;

        }

        public ResponseCls AssignFacilityToTrip(TripFacilityAssignReq row)
        {
            return _adminDAO.AssignFacilityToTrip(row);
        }

        public Task<BookingAll> GetAllBooking(BookingAllReq req)
        {
            return _adminDAO.GetAllBooking(req);
        }

        public List<DestinationWithTranslations> GetDestinationWithTranslations(DestinationReq req)
        {
            return _adminDAO.GetDestinationWithTranslations(req);
        }

        public Task<List<destination_main>> GetDestination_Mains(bool leaf)
        {
            return _adminDAO.GetDestination_Mains(leaf);
        }

        public List<FacilityAllWithSelect> GetFacilityAllWithSelect(long? trip_id)
        {
            return _adminDAO.GetFacilityAllWithSelect(trip_id);
        }

        public List<FacilityWithTranslationGrp> GetFacilityWithTranslation()
        {
            return _adminDAO.GetFacilityWithTranslation();
        }

        public Task<List<destination_img>> GetImgsByDestination(int? destination_id)
        {
            return _adminDAO.GetImgsByDestination(destination_id);
        }

        public Task<List<trip_img>> GetImgsByTrip(decimal? trip_id)
        {
            return _adminDAO.GetImgsByTrip(trip_id);
        }

        public List<TripsPickupResponseGrp> GetPickupsAllForTrip(PickupsReq req)
        {
            return _adminDAO.GetPickupsAllForTrip(req);
        }

        public Task<List<transfer_category>> GetTransfer_Categories()
        {
            return _adminDAO.GetTransfer_Categories();
        }

        public Task<List<trip_category>> GetTripCategories()
        {
            return _adminDAO.GetTripCategories();
        }

        public Task<List<TripTranslationGrp>> GetTripTranslationGrp(long? trip_id)
        {
            return _adminDAO.GetTripTranslationGrp(trip_id);
        }

        public Task<List<child_policy_setting>> GetTrip_ChildPolicy(long? trip_id)
        {
            return _adminDAO.GetTrip_ChildPolicy(trip_id);
        }

        public Task<List<TripMainCast>> GetTrip_Mains(int destination_id, int trip_type)
        {
            return _adminDAO.GetTrip_Mains(destination_id, trip_type);
        }

        public Task<List<trip_price>> GetTrip_Prices(long? trip_id)
        {
            return _adminDAO.GetTrip_Prices(trip_id);
        }

        public Task<CompanySettingCls> Get_CompanySetting(long company_id)
        {
            return _adminDAO.Get_CompanySetting(company_id);
        }

        public Task<List<currency>> Get_Currencies()
        {
            return _adminDAO.Get_Currencies();
        }

        public Task<List<ExchangeRateCls>> GetExchangeRates(string rateDate)
        {
            return _adminDAO.GetExchangeRates(rateDate);
        }

        public Task<List<tbl_language>> Get_Languages()
        {
            return _adminDAO.Get_Languages();
        }

        public ResponseCls saveDestinationImage(List<destination_img> row)
        {
            return _adminDAO.saveDestinationImage(row);
        }

        public ResponseCls SaveDestinationTranslations(destination_translation row)
        {
            return _adminDAO.SaveDestinationTranslations(row);
        }

        public ResponseCls SaveExchangeRate(List<exchange_rate> rows)
        {
            return _adminDAO.SaveExchangeRate(rows);
        }

        public ResponseCls SaveFacilityTranslation(FacilityTranslationReq row)
        {
            return _adminDAO.SaveFacilityTranslation(row);
        }

        public ResponseCls SaveMainDestination(destination_main row)
        {
            return _adminDAO.SaveMainDestination(row);
        }

        public ResponseCls SaveMainFacility(facility_main row)
        {
            return _adminDAO.SaveMainFacility(row);
        }

        public ResponseCls SaveMainTrip(trip_main row)
        {
            return _adminDAO.SaveMainTrip(row);
        }

        public ResponseCls SaveMainTripPickups(TripsPickupSaveReq row)
        {
            return _adminDAO.SaveMainTripPickups(row);
        }

        public ResponseCls SaveTransferCategory(TransferCategorySaveReq row)
        {
            return _adminDAO.SaveTransferCategory(row);
        }

        public ResponseCls SaveTripChildPolicy(ChildPolicyPricesReq row)
        {
            return _adminDAO.SaveTripChildPolicy(row);
        }

        public ResponseCls saveTripImage(List<trip_img> lst)
        {
            return _adminDAO.saveTripImage(lst);
        }

        public ResponseCls SaveTripPickupsTranslations(TripsPickupTranslationSaveReq row)
        {
            return _adminDAO.SaveTripPickupsTranslations(row);
        }

        public ResponseCls SaveTripPrices(TripPricesReq row)
        {
            return _adminDAO.SaveTripPrices(row);
        }

        public ResponseCls SaveTripTranslation(TripTranslationReq row)
        {
            return _adminDAO.SaveTripTranslation(row);
        }

        public ResponseCls UpdateDestinationImage(DestinationImgUpdateReq cls)
        {
            return _adminDAO.UpdateDestinationImage(cls);
        }

        public ResponseCls UpdateTripImage(TripImgUpdateReq trip)
        {
            return _adminDAO.UpdateTripImage(trip);
        }

        public Task<List<transfer_img>> GetImgsByTransfer(decimal? category_id)
        {
            return _adminDAO.GetImgsByTransfer(category_id);
        }

        public ResponseCls saveTransferImage(List<transfer_img> lst)
        {
            return _adminDAO.saveTransferImage(lst); 
        }

        public ResponseCls UpdateTransferImage(TransferImgUpdateReq cls)
        {
            return _adminDAO.UpdateTransferImage(cls);  
        }

        public ResponseCls SaveDestinationTypes(DestinationTypesDto row)
        {
            return _adminDAO.SaveDestinationTypes(row);
        }

        public List<DestinationTypesDto> GetTripTypesByDestination(int destinationId, int CategoryId)
        {
            return _adminDAO.GetTripTypesByDestination(destinationId, CategoryId);
        }

        public Task<List<trip_type>> GetTripTypes()
        {
            return _adminDAO.GetTripTypes();
        }

        public ResponseCls SavePriceDetails(PricesDeatilsReq row)
        {
            return _adminDAO.SavePriceDetails(row);
        }

        public Task<List<trip_prices_detail>> GetTrip_PricesDetails(long? trip_id)
        {
            return _adminDAO.GetTrip_PricesDetails(trip_id);
        }
    }
}
