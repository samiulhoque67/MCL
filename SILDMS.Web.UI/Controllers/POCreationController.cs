using SILDMS.Model;
using SILDMS.Service.DashboardV2;
using SILDMS.Service.PoCreation;
using SILDMS.Utillity;
using SILDMS.Utillity.Localization;
using SILDMS.Web.UI.Areas.SecurityModule;
using SILDMS.Web.UI.Areas.SecurityModule.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace SILDMS.Web.UI.Controllers
{
    public class POCreationController : Controller
    {

        private readonly IPOCreationService pOCreationService;
        private ValidationResult _respStatus;
        private readonly ILocalizationService _localizationService;
        private readonly string UserID;

        public POCreationController(IPOCreationService _pOCreationService)
        {
            pOCreationService = _pOCreationService;
            _respStatus = new ValidationResult();
            UserID = SILAuthorization.GetUserID();
        }

        // GET: POCreation

        [SILAuthorize]
        public ActionResult Index()
        {
            return View();
        }
        public async Task<dynamic> GetPOCreationDashBordData()
        {
            List<OBS_VendorCSRecmItem> result = new List<OBS_VendorCSRecmItem>();
            await Task.Run(() => pOCreationService.GetPOCreationDashBordData(UserID, out result));
            //var TotalPendingParking = pd.Count();
            //var OverBenchmark = pd.Where(o => Convert.ToInt32(o.BenchMark) < 0).Count();
            //var WithinBenchMark = pd.Where(o => Convert.ToInt32(o.BenchMark) >= 0).Count();

            //return Json(new { TotalPendingParking = pd.Count(), OverBenchmark = pd.Where(o => Convert.ToInt32(o.BenchMark) < 0).Count(), WithinBenchMark = pd.Where(o => Convert.ToInt32(o.BenchMark) >= 0).Count() }, JsonRequestBehavior.AllowGet);
            return Json(new { Message = "", result }, JsonRequestBehavior.AllowGet);
        }

        public async Task<dynamic> GetPoCreationClientInfo()
        {
            var CSClientList = new List<OBS_ClientReq>();
            await Task.Run(() => pOCreationService.GetPoCreationClientInfo(UserID, out CSClientList));
            var result = Json(new { CSClientList, msg = "CSClientList are loaded in the table." }, JsonRequestBehavior.AllowGet);
            result.MaxJsonLength = Int32.MaxValue;
            return result;
        }

        public async Task<dynamic> OBS_GetPOVendorsUsingClient(string ClientReqID,string WIInfoID)
        {
            var CSVendorList = new List<OBS_VendorCSRecm>();
            await Task.Run(() => pOCreationService.OBS_GetPOVendorsUsingClient(ClientReqID, WIInfoID,out CSVendorList));
            var result = Json(new { CSVendorList, msg = "CSVendorList are loaded in the table." }, JsonRequestBehavior.AllowGet);
            result.MaxJsonLength = Int32.MaxValue;
            return result;
        } 
        
        public async Task<dynamic> GetVendorPOQuotationItem(string VendorID, string ClientReqID,string WIInfoID)
        {
            var VenCSItemList = new List<OBS_VendorCSRecmItem>();
            await Task.Run(() => pOCreationService.GetVendorPOQuotationItem(VendorID, ClientReqID, WIInfoID, out VenCSItemList));
            var result = Json(new { VenCSItemList, msg = "CSVendorList are loaded in the table." }, JsonRequestBehavior.AllowGet);
            result.MaxJsonLength = Int32.MaxValue;
            return result;
        }

        public async Task<dynamic> GetVendorPOInfoTermList(string VendorID, string ClientReqID, string WIInfoID)
        {
            var VendorCSInfoTermList = new List<OBS_VendorCSRecmTerms>();
            await Task.Run(() => pOCreationService.GetVendorPOInfoTermList(VendorID, ClientReqID, WIInfoID, out VendorCSInfoTermList));
            var result = Json(new { VendorCSInfoTermList, msg = "VendorCSInfoTermList are loaded in the table." }, JsonRequestBehavior.AllowGet);
            result.MaxJsonLength = Int32.MaxValue;
            return result;
        }

        public async Task<dynamic> SaveVendorPOInfo(
      OBS_VendorCSRecm vendorCS,
      List<OBS_VendorCSRecmItem> vendorCSItem,
      List<OBS_VendorCSRecmTerms> vendorCSTerm,
      List<OBS_VendorCSRecmVendors> vendorCSItemWise)
        {
            vendorCS.RecommendedBy = UserID;
            // VendorCSInfoID is already bound from the JS model — no change needed here.
            // The data layer reads it and sets Action accordingly.
            string status = pOCreationService.SaveVendorPOInfo(vendorCS, vendorCSItem, vendorCSTerm, vendorCSItemWise);
            return Json(new { status }, JsonRequestBehavior.AllowGet);
        }


        [Authorize]
        public async Task<dynamic> SearchPO()
        {
            var SearchCSList = new List<Invitation>();
            await Task.Run(() => pOCreationService.SearchPOService(UserID, out SearchCSList));

            // FIXED: was  Json(new { SearchCSList, ... })  →  JS got res.data.SearchCSList
            // The view now reads res.data.SearchCSList || res.data.SearchPOList so both work.
            // Optionally rename for clarity:
            return Json(new { SearchPOList = SearchCSList, Msg = "" }, JsonRequestBehavior.AllowGet);
        }

        public async Task<dynamic> GetPOHeaderDetails(string PoPreparationID)
        {
            var POHeader = new POPreparationHeader();
            await Task.Run(() => pOCreationService.GetPOHeaderDetails(PoPreparationID, out POHeader));
            var result = Json(new { POHeader }, JsonRequestBehavior.AllowGet);
            result.MaxJsonLength = Int32.MaxValue;
            return result;
        }
    }
}