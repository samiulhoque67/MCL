using SILDMS.Model;
using SILDMS.Utillity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SILDMS.Service
{
    public interface IVendorQuotationService
    {
        ValidationResult GetServicesCategory(string action, out List<OBS_ServicesCategory> ownerLevelList);
        ValidationResult GetVendorReqItemListForVenQutn(string VendorID, string VendorReqID, out List<OBS_VendorReqItem> VendorReqItemList);
        ValidationResult GetShowVendorReqList(string UserID, out List<OBS_VendorQutn> ClientInfoSearchList);
        string SaveVendorQuotation(OBS_VendorQutn vendorQutn, List<OBS_VendorQutnItem> vendorQutnItem, List<OBS_VendorQutnTerms> vendorQutnTerm);
        ValidationResult GetVendorQutnSearchList(string UserID, out List<OBS_VendorQutn> VendorQutnSearchList);
        ValidationResult GetVendorQutnItemList(string VendorQutnID, out List<OBS_VendorQutnItem> VendorQutnItemList);
        ValidationResult GetVendorQutnTermList(string VendorQutnID, out List<OBS_VendorQutnTerms> VendorQutnTermList);
        ValidationResult GetVendorQutnTermAgainstFormList(string TermsID, out List<OBS_VendorQutnTerms> VendorQutnTermList);
        string DeleteVendorQutnItemAndTerm(string VendorQutnItemID, string VendorQutnTermID);
        ValidationResult GetTermsConditionsList(out List<OBS_Terms> TermsConditionsList);


        string UpdateDocumentID(string ClientReqID, string DocumentID);
    }
}

