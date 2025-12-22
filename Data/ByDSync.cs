using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using System.ServiceModel;
using System.Text;
using Report.Miscs;
using Report.Models;
using CsvHelper;
using System.Globalization;
using Report.Data.EFakturStructure;
using System.Reflection.Metadata;
using System.Net.Http.Headers;
using System.Net;
using Newtonsoft.Json;
using System.ComponentModel;
using MaintainCustInvoiceRequest;
using System.Xml.Linq;
using System;
using System.Drawing;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Server;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Collections;
using System.Configuration;
using Microsoft.CodeAnalysis;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.VisualBasic;
using NuGet.Protocol;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;
using TaxIdnProject.InternalService;

namespace Report.Data
{
    public class TextCollection
    {
        public string ParentObjectID { get; set; }
        public string TypeCode { get; set; }
        public string Text { get; set; }

        //public string NoFaktur { get; set; }
        //int incNumber;
    }

    public class ApplicationDbContext : DbContext
    {
        //public DbSet<EFakturNumber>? EFakturNumber { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer(@"Data Source=127.0.0.1\SQLEXPRESS;Initial Catalog=Report.Data;Integrated Security=True;Multiple Active Result Sets=True;Trust Server Certificate=True");
            //optionsBuilder.UseSqlServer(WebApplication.CreateBuilder().Configuration.GetConnectionString("ReportContext"));
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=SVR-SAP02\\STMSERVER2022;Initial Catalog=Report.Data;Integrated Security=True;Multiple Active Result Sets=True;Trust Server Certificate=True");
                //optionsBuilder.UseSqlServer("Data Source=DESKTOP-TEST;Initial Catalog=Report.Production;Integrated Security=True;Multiple Active Result Sets=True;Trust Server Certificate=True");
                //optionsBuilder.UseSqlServer(WebApplication.CreateBuilder().Configuration.GetConnectionString("ReportContext"));
            }
        }

        //DbContext dbtaxcontext;
        //public ApplicationDbContext(DbContext _dbcontext)
        //{
        //    dbtaxcontext = _dbcontext;
        //}
    }

    public class ByDSync
    {
        ReportContext taxcontext;
        UniversalLockSevice uls;
        public ByDSync(ReportContext _context, UniversalLockSevice _uls)
        {
            taxcontext = _context;
            uls = _uls;
        }

        public ByDSync(ReportContext _context)
        {
            taxcontext = _context;
            uls = null;
        }

        //public IList<EFakturNumber> EFakturNumbers { get; set; } = default!;

        DateTime? tanggalDariString;
        DateTime? tanggalSampaiString;
        string? kodeCustomerString;

        private const string SessionTglDari = "_TglDari";
        private const string SessionTglSampai = "_TglSampai";
        private const string SessionKdeCustomer = "_KodeCustomer";

        public string? getSupplierNPWP(HttpClient client, Parameters param, Utils utils, string sellerPartyNum)
        {
            string npwp = "";

            string endpointAddress = param.uriAPI["SupplierMaster"] + String.Format("&$filter=InternalID eq '{0}'", sellerPartyNum);

            var responseSupplier = client.GetAsync(endpointAddress);
            responseSupplier.Wait();

            var resultSupplier = responseSupplier.Result;
            string? jsonRawSupplier;
            JArray? jsonSupplierEnumerable = null;

            if (resultSupplier.IsSuccessStatusCode)
            {
                var messageResponseSupplier = resultSupplier.Content.ReadAsStringAsync();
                messageResponseSupplier.Wait();

                jsonRawSupplier = messageResponseSupplier.Result;
                jsonSupplierEnumerable = utils.parseJson(jsonRawSupplier);
            }

            if (jsonSupplierEnumerable?.Count > 0)
            {
                JArray? supplierTaxNumber = jsonSupplierEnumerable.First().Value<JArray>("TaxNumber");

                JToken? npwpToken = supplierTaxNumber?.FirstOrDefault(x => (string)x["TaxIdentificationNumberTypeCode"] == "1");

                if (npwpToken != null)
                {
                    npwp = npwpToken.Value<JToken>("PartyTaxID").ToString();
                }
                else
                {
                    if (supplierTaxNumber.Count > 0)
                    {
                        npwpToken = supplierTaxNumber?.First();

                        if (npwpToken != null)
                        {
                            npwp = npwpToken.Value<JToken>("PartyTaxID").ToString();
                        }
                    }
                }

            }

            return npwp;
        }

        public string? getCustomerNPWP(HttpClient client, Parameters param, Utils utils, string buyerPartyNum)
        {
            string npwp = "";

            string endpointAddress = param.uriAPI["CustomerMaster"] + String.Format("&$filter=InternalID eq '{0}'", buyerPartyNum);

            var responseSupplier = client.GetAsync(endpointAddress);
            responseSupplier.Wait();

            var resultSupplier = responseSupplier.Result;
            string? jsonRawSupplier;
            JArray? jsonSupplierEnumerable = null;

            if (resultSupplier.IsSuccessStatusCode)
            {
                var messageResponseSupplier = resultSupplier.Content.ReadAsStringAsync();
                messageResponseSupplier.Wait();

                jsonRawSupplier = messageResponseSupplier.Result;
                jsonSupplierEnumerable = utils.parseJson(jsonRawSupplier);
            }

            if (jsonSupplierEnumerable?.Count > 0)
            {
                JArray? supplierTaxNumber = jsonSupplierEnumerable.First().Value<JArray>("TaxNumber");

                JToken? npwpToken = supplierTaxNumber?.FirstOrDefault(x => (string)x["TaxIdentificationNumberTypeCode"] == "1");

                if (npwpToken != null)
                {
                    npwp = npwpToken.Value<JToken>("TaxNumberID").ToString();
                }
                else
                {
                    if (supplierTaxNumber.Count > 0)
                    {
                        npwpToken = supplierTaxNumber?.First();

                        if (npwpToken != null)
                        {
                            npwp = npwpToken.Value<JToken>("TaxNumberID").ToString();
                        }
                    }
                }

            }

            return npwp;
        }

        public string? getCustomerObjectID(HttpClient client, Parameters param, Utils utils, string buyerPartyNum)
        {
            string objectid = "";

            string endpointAddress = param.uriAPI["CustomerMaster"] + String.Format("&$filter=InternalID eq '{0}'", buyerPartyNum);

            var responseSupplier = client.GetAsync(endpointAddress);
            responseSupplier.Wait();

            var resultSupplier = responseSupplier.Result;
            string? jsonRawSupplier;
            JArray? jsonSupplierEnumerable = null;

            if (resultSupplier.IsSuccessStatusCode)
            {
                var messageResponseSupplier = resultSupplier.Content.ReadAsStringAsync();
                messageResponseSupplier.Wait();

                jsonRawSupplier = messageResponseSupplier.Result;
                jsonSupplierEnumerable = utils.parseJson(jsonRawSupplier);
            }

            if (jsonSupplierEnumerable?.Count > 0)
            {
                JArray? supplierTaxNumber = jsonSupplierEnumerable.First().Value<JArray>("TaxNumber");

                JToken? objectToken = supplierTaxNumber?.FirstOrDefault(x => (string)x["CountryCode"] == "ID");

                objectid = objectToken.Value<JToken>("ParentObjectID").ToString();
            }
            return objectid;
        }

        public LtFakturOut getSegment(HttpClient client, Parameters param, Utils utils, string objectid)
        {
            string lt = "LT";
            string blok = "";
            string kelurahan = "";
            string jalan = "";
            string kabupaten = "";
            string kecamatan = "";
            string kodepos = "";
            string nomor = "";
            string telpon = "";
            string provinsi = "";
            string rt = "";
            string rw = "";

            string endpointAddress = param.uriAPI["SegmentAddress"] + String.Format("&$filter=startswith(ParentObjectID ,'{0}')", objectid);

            var responseAddress = client.GetAsync(endpointAddress);
            responseAddress.Wait();

            var resultAddress = responseAddress.Result;
            string? jsonRawAddress;
            JArray? jsonAddressEnumerable = null;

            if (resultAddress.IsSuccessStatusCode)
            {
                var messageResponseSupplier = resultAddress.Content.ReadAsStringAsync();
                messageResponseSupplier.Wait();

                jsonRawAddress = messageResponseSupplier.Result;
                jsonAddressEnumerable = utils.parseJson(jsonRawAddress);
            }

            if (jsonAddressEnumerable?.Count > 0)
            {
                JToken? postalAddress = jsonAddressEnumerable.Value<JToken>(0);
                string? rtrw = postalAddress.Value<JToken>("StreetPrefixName").ToString();
                if (rtrw != "")
                {
                    rt = rtrw.Split('/')[0] ?? "";
                    rw = rtrw.Split('/')[1] ?? "";
                }
                string? blokno = postalAddress.Value<JToken>("HouseID").ToString();
                if (blokno != "")
                {
                    blok = blokno.Split('/')[0] ?? "";
                    nomor = blokno.Split('/')[1] ?? "";
                }
                kelurahan = postalAddress.Value<JToken>("StreetSuffixName").ToString();
                kecamatan = postalAddress.Value<JToken>("DistrictName").ToString();
                kabupaten = postalAddress.Value<JToken>("CityName").ToString();
                provinsi = postalAddress.Value<JToken>("POBoxID").ToString();
                kodepos = postalAddress.Value<JToken>("StreetPostalCode").ToString();
                telpon = postalAddress.Value<JToken>("CountyName").ToString();
                jalan = postalAddress.Value<JToken>("StreetName").ToString();
            }

            LtFakturOut ltFakturOut = new LtFakturOut();

            ltFakturOut.LT = lt;
            ltFakturOut.BLOK = blok;
            ltFakturOut.KELURAHAN = kelurahan;
            ltFakturOut.JALAN = jalan;
            ltFakturOut.KABUPATEN = kabupaten;
            ltFakturOut.KECAMATAN = kecamatan;
            ltFakturOut.KODE_POS = kodepos;
            ltFakturOut.NOMOR = nomor;
            ltFakturOut.NOMOR_TELEPON = telpon;
            ltFakturOut.PROPINSI = provinsi;
            ltFakturOut.RT = rt;
            ltFakturOut.RW = rw;

            return ltFakturOut;
        }

        //public void populateEfakturIn(DateOnly dariTanggal, DateOnly sampaiTanggal, string kodeSupplier)
        //{
        //    Parameters param = new Parameters();
        //    Utils utils = new Utils();

        //    string tanggal;
        //    DateTime date = DateTime.MinValue;

        //    taxcontext.Database.ExecuteSqlRaw("DELETE FROM " + param.tableName["SupplierInvoice"]+ " WHERE isMasukan = 1");

        //    using (var client = new HttpClient())
        //    {                
        //        var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]); 
        //        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

        //        string filter = "";

        //        if (kodeSupplier == "")
        //        {
        //            filter = String.Format("&$filter=TransactionDate ge datetime'{0}' and " +
        //            "TransactionDate le datetime'{1}' and PostingStatusCode eq '3'"
        //            , dariTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"), sampaiTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
        //        }
        //        else
        //        {
        //            filter = String.Format("&$filter=TransactionDate ge datetime'{0}' and " +
        //            "TransactionDate le datetime'{1}' and PostingStatusCode eq '3' and " +
        //            "SellerParty/PartyID eq '{2}'", dariTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"), 
        //            sampaiTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"), kodeSupplier);
        //        }

        //        string uriTarget = param.uriAPI["SupplierInvoiceItem"] + filter;

        //        var responseTask = client.GetAsync(uriTarget);
        //        responseTask.Wait();

        //        var result = responseTask.Result;

        //        if (!result.IsSuccessStatusCode)
        //        {
        //            throw new Exception();
        //        }

        //        var message = result.Content.ReadAsStringAsync();
        //        message.Wait();

        //        string jsonRaw = message.Result;
        //        JArray jsonEnumerableData = utils.parseJson(jsonRaw);

        //        List<PLContainer> eFaktur = new List<PLContainer>();

        //        foreach (JObject data in jsonEnumerableData)
        //        {
        //            PLContainer eFakturContainer = new PLContainer();

        //            JToken? sellerParty = data.Value<JToken>("SellerParty");
        //            JArray? sellerPartyName = sellerParty?.Value<JArray>("SellerPartyName");
        //            string? sellerName = sellerPartyName?.First()?.Value<JToken>("FormattedName")?.ToString();
        //            JArray? sellerPartyAddress = sellerParty?.Value<JArray>("SellerPartyAddress");
        //            string? sellerAddress = sellerPartyAddress?.First()?.Value<JToken>("FormattedPostalAddressDescription")?.ToString();
        //            string? sellerPartyNum = sellerParty?.Value<JToken>("PartyID")?.ToString();
        //            JArray? invoiceItem = data.Value<JArray?>("Item");

        //            string? npwp = getSupplierNPWP(client, param, utils, sellerPartyNum);

        //            tanggal = data.Value<JToken>("InvoiceDate").ToString();

        //            if(tanggal != "")
        //                date = DateTime.Parse(tanggal);

        //            eFakturContainer.isMasukan = true;
        //            eFakturContainer.FM = "FM";
        //            eFakturContainer.KD_JENIS_TRANSAKSI = "01";
        //            eFakturContainer.FG_PENGGANTI = "0";

        //            eFakturContainer.NOMOR_FAKTUR = "";
        //            eFakturContainer.MASA_PAJAK = date.Month.ToString();
        //            eFakturContainer.TAHUN_PAJAK = date.Year.ToString();
        //            eFakturContainer.NPWP = npwp;
        //            eFakturContainer.NAMA = sellerName;
        //            eFakturContainer.ALAMAT_LENGKAP = sellerAddress;

        //            string jumlahDppText = data.Value<JToken>("TotalNetAmount").ToString();
        //            string jumlahPpnText = data.Value<JToken>("TotalTaxAmount").ToString();

        //            string[] dppText, ppnText;

        //            dppText = jumlahDppText.Split('.', StringSplitOptions.TrimEntries);
        //            ppnText = jumlahPpnText.Split('.', StringSplitOptions.TrimEntries);

        //            eFakturContainer.JUMLAH_DPP = double.Parse(dppText[0]);
        //            eFakturContainer.JUMLAH_PPN = double.Parse(ppnText[0]);
        //            eFakturContainer.JUMLAH_PPNBM = 0;

        //            eFakturContainer.isKreditable = false;
        //            eFakturContainer.TANGGAL_FAKTUR = date;

        //            eFakturContainer.invNum = data.Value<JToken>("ObjectID").ToString();

        //            if (eFakturContainer.invNum == null)
        //                eFakturContainer.invNum = "-";

        //            eFaktur.Add(eFakturContainer);

        //            /*foreach (JObject invcItem in invoiceItem)
        //            {
        //                string hargaNetText = invcItem.Value<JToken>("NetAmount")?.ToString();
        //                hargaNetText = hargaNetText.Replace('.', ',');
        //                //string[] hargaNetSplit = hargaNetText.Split('.', StringSplitOptions.TrimEntries);

        //                string qtyText = invcItem.Value<JToken>("Quantity")?.ToString();
        //                qtyText = qtyText.Replace(".", ",");
        //                //string[] qtySplit = qtyText.Split('.', StringSplitOptions.TrimEntries);

        //                string hargaTotalText = invcItem.Value<JToken>("GrossAmount")?.ToString();
        //                hargaTotalText = hargaTotalText.Replace('.', ',');
        //                //string[] hargaTotalSplit = hargaTotalText.Split('.', StringSplitOptions.TrimEntries);

        //                string nilaiPpnText = invcItem.Value<JToken>("TaxAmount")?.ToString();
        //                nilaiPpnText = nilaiPpnText.Replace('.', ',');
        //                //string[] nilaiPpnSplit = nilaiPpnText.Split('.', StringSplitOptions.TrimEntries);

        //                double hargaNetAmount = double.Parse(hargaNetText);
        //                double qtyAmount = double.Parse(qtyText);
        //                double hargaTotalAmount = double.Parse(hargaTotalText);
        //                double nilaiPpnAmount = double.Parse(nilaiPpnText);

        //                eFakturContainer = new PLContainer();

        //                eFakturContainer.isMasukan = true;
        //                eFakturContainer.OF = "OF";
        //                eFakturContainer.refInvNum = data?.Value<JToken>("ID")?.ToString();
        //                eFakturContainer.KODE_OBJEK = invcItem.Value<JToken>("ProductID")?.ToString();
        //                eFakturContainer.NAMA_OBJEK = invcItem.Value<JToken>("Description")?.ToString();

        //                if (hargaNetAmount != 0 && qtyAmount != 0)
        //                {
        //                    eFakturContainer.HARGA_SATUAN = Math.Round(hargaNetAmount / qtyAmount, 2);
        //                }

        //                eFakturContainer.HARGA_TOTAL = hargaTotalAmount;
        //                eFakturContainer.DPP = hargaNetAmount;
        //                eFakturContainer.PPN = nilaiPpnAmount;

        //                eFakturContainer.invNum = data.Value<JToken>("ID").ToString();

        //                if (eFakturContainer.invNum == null)
        //                    eFakturContainer.invNum = "-";

        //                eFaktur.Add(eFakturContainer);
        //            }*/
        //        }

        //        taxcontext.PLContainer.AddRange(eFaktur);
        //        taxcontext.SaveChanges();
        //    }
        //}

        public static string? OnGetSrfToken(CookieContainer cookieContainer)
        {
            Parameters param = new Parameters();
            HttpHeaders header;

            string token;

            using (var handler = new HttpClientHandler())
            {
                handler.CookieContainer = cookieContainer;
                handler.UseCookies = true;

                using (var client = new HttpClient(handler))
                {
                    var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    string uriTarget = param.uriAPI["CustomerInvoice"];

                    client.DefaultRequestHeaders.Add("x-csrf-token", "fetch");

                    var responseTask = client.GetAsync(uriTarget);
                    responseTask.Wait();

                    header = responseTask.Result.Headers;

                    IEnumerable<Cookie> responseCookies = cookieContainer.GetCookies(new Uri(uriTarget));
                }
            }

            token = header.GetValues("x-csrf-token").First();

            return token;
        }

        //public string? populateEfakturOut(DateOnly dariTanggal, DateOnly sampaiTanggal, string kodeCustomer)
        //{
        //    string cntData = "";

        //    Parameters param = new Parameters();
        //    Utils utils = new Utils();

        //    string tanggal;
        //    int incNumber = 0;
        //    DateTime date = DateTime.MinValue;

        //    //taxcontext.Database.ExecuteSqlRaw("DELETE FROM " + param.tableName["CustomerInvoice"] + " WHERE isMasukan = 0");

        //    using (var client = new HttpClient())
        //    {
        //        var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
        //        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

        //        //HTTP GET
        //        string filter = "";

        //        if (kodeCustomer == "")
        //        {
        //            filter = String.Format("&$filter=Date ge datetime'{0}' and " +
        //            "Date le datetime'{1}' and ProcessingTypeCode eq 'CI'"
        //            , dariTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"), sampaiTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
        //        }
        //        else
        //        {
        //            filter = String.Format("&$filter=Date ge datetime'{0}' and " +
        //            "Date le datetime'{1}' and ProcessingTypeCode eq 'CI' and ReleaseStatusCode eq '3' and " +
        //            "BuyerParty/PartyID eq '{2}'", dariTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"),
        //            sampaiTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"), kodeCustomer);
        //        }

        //        string uriTarget = param.uriAPI["CustomerInvoice"] + filter;

        //        var responseTask = client.GetAsync(uriTarget);
        //        responseTask.Wait();

        //        var result = responseTask.Result;

        //        if (!result.IsSuccessStatusCode)
        //        {
        //            throw new Exception();
        //        }

        //        var message = result.Content.ReadAsStringAsync();
        //        message.Wait();

        //        string jsonRaw = message.Result;
        //        JArray jsonEnumerableData = utils.parseJson(jsonRaw);

        //        List<PLContainer> eFaktur = new List<PLContainer>();

        //        /*MaintainCustInvoiceRequest.MaintainBundleRequest bundleRequest = new MaintainCustInvoiceRequest.MaintainBundleRequest();
        //        MaintainCustInvoiceRequest.MaintainBundleResponse bundleResponse = new MaintainCustInvoiceRequest.MaintainBundleResponse();

        //        BasicHttpsBinding httpsBinding = new BasicHttpsBinding();
        //        EndpointAddress endpointAddress = new EndpointAddress("");

        //        MaintainCustInvoiceRequest.ManageCustomerInvoiceRequestInClient requestInClient = new MaintainCustInvoiceRequest.ManageCustomerInvoiceRequestInClient(httpsBinding, endpointAddress);

        //        requestInClient.MaintainBundle(bundleRequest.CustomerInvoiceRequestBundleMaintainRequest_sync);*/

        //        foreach (JObject data in jsonEnumerableData)
        //        {
        //            PLContainer eFakturContainer = new PLContainer();

        //            JToken? BuyerInvoiceText = data.Value<JToken>("CustomerInvoiceCustomerInvoiceText");
        //            string? buyerText = BuyerInvoiceText?.FirstOrDefault()?.Value<JToken>("Text")?.ToString();
        //            string? checkedID = data.Value<JToken>("ID").ToString();
        //            string? status = data.Value<JToken>("ReleaseStatusCodeText").ToString();
        //            string? CancelStatus = data.Value<JToken>("CancellationDocumentIndicator").ToString();
        //            if (status != "Released" || CancelStatus == "True")
        //                continue;
        //            if (buyerText == null)
        //                buyerText = "";
        //            int? lenBuyerText = buyerText.Length ;

        //            if (lenBuyerText > 0)
        //                continue;

        //            int chkMatch = 0;

        //            var invID = taxcontext.PLContainer
        //                .Select(x => new { x.invNum }).Distinct().ToList();

        //            foreach (var container in invID)
        //            {
        //                if (checkedID == container.invNum)
        //                    chkMatch = 1;
        //            }

        //            if (chkMatch == 1)
        //                continue;

        //            JToken? BuyerParty = data.Value<JToken>("BuyerParty");
        //            JArray? BuyerPartyName = BuyerParty?.Value<JArray>("BuyerPartyName");
        //            string? buyerName = BuyerPartyName?.First()?.Value<JToken>("FormattedName")?.ToString();
        //            JArray? BuyerPartyAddress = BuyerParty?.Value<JArray>("BuyerPartyFormattedAddress");
        //            string? buyerAddress = BuyerPartyAddress?.First()?.Value<JToken>("FormattedPostalAddressDescription")?.ToString();
        //            string? buyerPartyNum = BuyerParty?.Value<JToken>("PartyID")?.ToString();
        //            JArray? invoiceItem = data.Value<JArray?>("Item");

        //            string? npwp = this.getCustomerNPWP(client, param, utils, buyerPartyNum);

        //            string? objectid = this.getCustomerObjectID(client, param, utils, buyerPartyNum);         

        //            npwp = npwp.Replace(".", "");
        //            npwp = npwp.Replace("-", "");

        //            //LtFakturOut ltFaktur = this.getSegment(client, param, utils, objectid);

        //            //eFakturContainer.LT = ltFaktur.LT;
        //            //eFakturContainer.BLOK = ltFaktur.BLOK;
        //            //eFakturContainer.KELURAHAN = ltFaktur.KELURAHAN;
        //            //eFakturContainer.JALAN = ltFaktur.JALAN;
        //            //eFakturContainer.KABUPATEN = ltFaktur.KABUPATEN;
        //            //eFakturContainer.KECAMATAN = ltFaktur.KECAMATAN;
        //            //eFakturContainer.KODE_POS = ltFaktur.KODE_POS;
        //            //eFakturContainer.NOMOR = ltFaktur.NOMOR;
        //            //eFakturContainer.NOMOR_TELEPON = ltFaktur.NOMOR_TELEPON;
        //            //eFakturContainer.PROPINSI = ltFaktur.PROPINSI;
        //            //eFakturContainer.RT = ltFaktur.RT;
        //            //eFakturContainer.RW = ltFaktur.RW;

        //            tanggal = data.Value<JToken>("Date").ToString();

        //            if (tanggal != "")
        //                date = DateTime.Parse(tanggal);

        //            eFakturContainer.isMasukan = false;
        //            eFakturContainer.FK = "FK";
        //            eFakturContainer.KD_JENIS_TRANSAKSI = "01";
        //            eFakturContainer.FG_PENGGANTI = "0";
        //            eFakturContainer.IsChecked = false;
        //            eFakturContainer.IsChecked2 = false;

        //            int? idFaktur = 0;
        //            string? noFakturNew;
        //            string? noFaktur = eFakturContainer.NOMOR_FAKTUR;
        //            string? noAwal = "";
        //            string? noAkhir = "";
        //            string? noTerakhir = "";
        //            Int32? autoNumber = 0;
        //            Int64? noAwalNumber = 0;
        //            Int64? noAkhirNumber = 0;
        //            Int64? noTerakhirNumber = 0;

        //            ApplicationDbContext updDB = new ApplicationDbContext();

        //            var fakturNumber = updDB.EFakturNumber;

        //            foreach (EFakturNumber container in fakturNumber)
        //            {
        //                idFaktur = container.ID;
        //                noAwal = container.NOMOR_AWAL;
        //                noAkhir = container.NOMOR_AKHIR;
        //                noTerakhir = container.NOMOR_TERAKHIR;

        //                if (noTerakhir == noAkhir || (noTerakhir != null && noTerakhir == noFaktur))
        //                    continue;
        //                else
        //                    break;
        //            }

        //            //using (var context = new ReportContext())
        //            //{
        //            //    var efakturNum = context.EFakturNumber.ToList();
        //            //    foreach (EFakturNumber container in efakturNum)
        //            //    {
        //            //        idFaktur = container.ID;
        //            //        noAwal = container.NOMOR_AWAL;
        //            //        noAkhir = container.NOMOR_AKHIR;
        //            //        noTerakhir = container.NOMOR_TERAKHIR;

        //            //        if (noTerakhir == noAkhir || (noTerakhir != null && noTerakhir == noFaktur))
        //            //            continue;
        //            //        else
        //            //            break;
        //            //    }
        //            //}

        //            if (noTerakhir == null)
        //            {
        //                noFaktur = noAwal;
        //            }
        //            else
        //            {                      
        //                noAwalNumber = Int64.Parse(noAwal.Replace("-", string.Empty));
        //                noAkhirNumber = Int64.Parse(noAkhir.Replace("-", string.Empty));
        //                noTerakhirNumber = Int64.Parse(noTerakhir.Replace("-", string.Empty));

        //                if (noTerakhirNumber >= noAwalNumber && noTerakhirNumber <= noAkhirNumber)
        //                {
        //                    noAwal = noTerakhir.Substring(0, noTerakhir.IndexOf('-', noTerakhir.IndexOf('-') + 1));
        //                    noTerakhir = noTerakhir.Substring(noTerakhir.LastIndexOf('-') + 1);

        //                    autoNumber = Int32.Parse(noTerakhir);
        //                    autoNumber = autoNumber + 1;

        //                    noFaktur = noAwal + "-" + autoNumber.ToString();
        //                    noFakturNew = noFaktur;
        //                }
        //            }

        //            //taxcontext.Database.ExecuteSqlRaw("UPDATE " + param.tableName["FakturNumber"] + " SET NOMOR_TERAKHIR = '" + noFaktur + "', TANGGAL_UPDATE = '" + DateTime.Now + "' WHERE ID = " + idFaktur);
        //            taxcontext.Database.ExecuteSqlRaw("UPDATE " + param.tableName["FakturNumber"] + " SET NOMOR_TERAKHIR = '" + noFaktur + "', TANGGAL_UPDATE = " + "GETDATE()" + " WHERE ID = " + idFaktur);

        //            eFakturContainer.NOMOR_FAKTUR = noFaktur;
        //            eFakturContainer.MASA_PAJAK = date.Month.ToString();
        //            eFakturContainer.TAHUN_PAJAK = date.Year.ToString();
        //            eFakturContainer.NPWP = npwp;
        //            eFakturContainer.NAMA = buyerName;
        //            eFakturContainer.ALAMAT_LENGKAP = buyerAddress;

        //            string jumlahDppText = data.Value<JToken>("TotalNetAmount").ToString();
        //            string jumlahPpnText = data.Value<JToken>("TotalTaxAmount").ToString();

        //            string[] dppText, ppnText;

        //            //dppText = jumlahDppText.Split('.', StringSplitOptions.TrimEntries);
        //            //ppnText = jumlahPpnText.Split('.', StringSplitOptions.TrimEntries);

        //            //jumlahPpnText = jumlahPpnText.Replace('.', ',');
        //            //jumlahDppText = jumlahDppText.Replace('.', ',');

        //            if (jumlahPpnText.Contains('.'))
        //            {
        //                int index = jumlahPpnText.IndexOf('.');
        //                jumlahPpnText = jumlahPpnText.Substring(0, index);
        //            }
        //            if (jumlahDppText.Contains('.'))
        //            {
        //                int index = jumlahDppText.IndexOf('.');
        //                jumlahDppText = jumlahDppText.Substring(0, index);
        //            }

        //            eFakturContainer.JUMLAH_DPP = double.Parse(jumlahDppText);
        //            eFakturContainer.JUMLAH_PPN = double.Parse(jumlahPpnText);
        //            eFakturContainer.JUMLAH_PPNBM = 0;

        //            eFakturContainer.isKreditable = false;
        //            eFakturContainer.TANGGAL_FAKTUR = date;

        //            eFakturContainer.invNum = data.Value<JToken>("ID").ToString();                

        //            if (eFakturContainer.invNum == null)
        //                eFakturContainer.invNum = "-";

        //            string inv = "NO INV : " + data.Value<JToken>("ID").ToString();
        //            string refer = data.Value<JToken>("ObjectID").ToString();
        //            string reference = inv + " | " + refer;
        //            eFakturContainer.REFERENSI = reference;

        //            if (buyerPartyNum == null)
        //                continue;

        //            if (date >= dariTanggal.ToDateTime(TimeOnly.MinValue) && date <= sampaiTanggal.ToDateTime(TimeOnly.MinValue))
        //            {
        //                eFaktur.Add(eFakturContainer);
        //            }
        //            else
        //            {
        //                continue;
        //            }

        //            foreach (JObject invcItem in invoiceItem)
        //            {         
        //                string hargaNetText = invcItem.Value<JToken>("NetAmount")?.ToString();
        //                if (hargaNetText.Contains('.'))
        //                {
        //                    int index = hargaNetText.IndexOf('.');
        //                    hargaNetText = hargaNetText.Substring(0, index);
        //                }

        //                string qtyText = invcItem.Value<JToken>("Quantity")?.ToString();
        //                if (qtyText.Contains('.'))
        //                {
        //                    int index = qtyText.IndexOf('.');
        //                    qtyText = qtyText.Substring(0, index);
        //                }

        //                string hargaTotalText = invcItem.Value<JToken>("GrossAmount")?.ToString();
        //                if (hargaTotalText.Contains('.'))
        //                {
        //                    int index = hargaTotalText.IndexOf('.');
        //                    hargaTotalText = hargaTotalText.Substring(0, index);
        //                }

        //                string nilaiPpnText = invcItem.Value<JToken>("TaxAmount")?.ToString();
        //                if (nilaiPpnText.Contains('.'))
        //                {
        //                    int index = nilaiPpnText.IndexOf('.');
        //                    nilaiPpnText = nilaiPpnText.Substring(0, index);
        //                }

        //                double hargaNetAmount = double.Parse(hargaNetText);
        //                double qtyAmount = double.Parse(qtyText);
        //                double hargaTotalAmount = double.Parse(hargaTotalText);
        //                double nilaiPpnAmount = double.Parse(nilaiPpnText);

        //                eFakturContainer = new PLContainer();

        //                eFakturContainer.isMasukan = false;
        //                eFakturContainer.OF = "OF";
        //                eFakturContainer.refInvNum = data?.Value<JToken>("ID")?.ToString();
        //                eFakturContainer.KODE_OBJEK = invcItem.Value<JToken>("ProductID")?.ToString();
        //                eFakturContainer.NAMA_OBJEK = invcItem.Value<JToken>("Description")?.ToString();

        //                if (hargaNetAmount != 0 && qtyAmount != 0)
        //                {
        //                    eFakturContainer.HARGA_SATUAN = Math.Round(hargaNetAmount / qtyAmount, 2);
        //                }

        //                eFakturContainer.JUMLAH_BARANG = qtyAmount;
        //                eFakturContainer.HARGA_TOTAL = eFakturContainer.HARGA_SATUAN * eFakturContainer.JUMLAH_BARANG;//hargaTotalAmount;
        //                eFakturContainer.DPP = hargaNetAmount;
        //                eFakturContainer.PPN = nilaiPpnAmount;

        //                eFakturContainer.invNum = data.Value<JToken>("ID").ToString();
        //                eFakturContainer.REFERENSI = reference;
        //                eFakturContainer.IsChecked = false;
        //                eFakturContainer.IsChecked2 = false;

        //                if (eFakturContainer.invNum == null)
        //                    eFakturContainer.invNum = "-";

        //                eFaktur.Add(eFakturContainer);
        //            }
        //            incNumber++;
        //        }
        //        if (incNumber != 0)
        //        {
        //            cntData = incNumber.ToString() + " new data has been downloaded.";
        //        }
        //        else
        //        {
        //            cntData = "empty";
        //        }

        //        taxcontext.PLContainer.AddRange(eFaktur);
        //        taxcontext.SaveChanges();
        //    }
        //    return cntData;
        //}

        //public LtFakturOut standarLTRow()
        //{
        //    LtFakturOut ltFakturOut = new LtFakturOut();

        //    ltFakturOut.LT = "FAPR";
        //    ltFakturOut.BLOK = "Plaza Bank Index lt. 7";
        //    ltFakturOut.KELURAHAN = "Gondangdia";
        //    ltFakturOut.NPWP = "32054485650220002";
        //    ltFakturOut.JALAN = "Jl. M.H. Thamrin No.57";
        //    ltFakturOut.KABUPATEN = "Jakarta Pusat";
        //    ltFakturOut.KECAMATAN = "Menteng";
        //    ltFakturOut.KODE_POS = "10350";
        //    ltFakturOut.NAMA = "PT. Standard Toyo Polymer";
        //    ltFakturOut.NOMOR = "57";
        //    ltFakturOut.NOMOR_TELEPON = "021-2235568";
        //    ltFakturOut.PROPINSI = "DKI Jakarta";
        //    ltFakturOut.RT = "09";
        //    ltFakturOut.RW = "05";

        //    return ltFakturOut;
        //}

        //public IList<EFakturAddress> EFakturAddress { get; set; } = default!;

        //public void generateCSV(MemoryStream stream, DateTime? tanggalDariString, DateTime? tanggalSampaiString, string? kodeCustomerString, bool isOut = true)
        //{
        //    PLContainer eFakturContainer = new PLContainer();

        //    var fakturContainersQuery = taxcontext.PLContainer.AsQueryable();
        //    if (!string.IsNullOrEmpty(kodeCustomerString))
        //    {
        //        fakturContainersQuery = fakturContainersQuery.Where(f => f.NPWP == kodeCustomerString);
        //    }
        //    var fakturContainers = fakturContainersQuery.ToList();
        //    //var fakturContainers = taxcontext.PLContainer;
        //    CultureInfo enUS = new CultureInfo("en-US");
        //    DateOnly dateValue;
        //    string dateString;
        //    string npwp = "";

        //    using (var writer = new StreamWriter(stream, leaveOpen: true))
        //    {
        //        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture, leaveOpen: true))
        //        {
        //            if (isOut)
        //            {
        //                csv.WriteHeader<HeaderFakturOut>();
        //                csv.NextRecord();
        //                csv.WriteHeader<LtFakturOut>();
        //                csv.NextRecord();
        //                csv.WriteHeader<ObjekFakturOut>();
        //                csv.NextRecord();

        //                LtFakturOut ltFaktur;//ltFaktur = standarLTRow();
        //                HeaderFakturOut headerFaktur;
        //                ObjekFakturOut  objekFaktur;

        //                foreach (PLContainer container in fakturContainers.Where(x => x.isMasukan == false && x.OF == null && 
        //                    x.TANGGAL_FAKTUR >= tanggalDariString && x.TANGGAL_FAKTUR <= tanggalSampaiString && x.IsChecked == false))
        //                {
        //                    var getAddress = taxcontext.EFakturAddress.Where(a => a.NPWP == container.NPWP).ToList();

        //                    ltFaktur = new LtFakturOut();

        //                    if (getAddress.Count != 0)
        //                    {

        //                        ltFaktur.LT = "1";
        //                        ltFaktur.BLOK = getAddress[0].BLOK;
        //                        ltFaktur.KELURAHAN = getAddress[0].KELURAHAN;
        //                        ltFaktur.NPWP = getAddress[0].NPWP;
        //                        ltFaktur.JALAN = getAddress[0].ALAMAT_LENGKAP;
        //                        ltFaktur.KABUPATEN = getAddress[0].KABUPATEN;
        //                        ltFaktur.KECAMATAN = getAddress[0].KECAMATAN;
        //                        ltFaktur.KODE_POS = getAddress[0].KODE_POS;
        //                        ltFaktur.NAMA = getAddress[0].NAMA;
        //                        ltFaktur.NOMOR = getAddress[0].NOMOR;
        //                        ltFaktur.NOMOR_TELEPON = getAddress[0].NOMOR_TELEPON;
        //                        ltFaktur.PROPINSI = getAddress[0].PROPINSI;
        //                        ltFaktur.RT = getAddress[0].RT;
        //                        ltFaktur.RW = getAddress[0].RW;
        //                    }
        //                    else
        //                    {
        //                        ltFaktur.LT = container.LT;
        //                        ltFaktur.BLOK = container.BLOK;
        //                        ltFaktur.KELURAHAN = container.KELURAHAN;
        //                        ltFaktur.NPWP = container.NPWP;
        //                        ltFaktur.JALAN = container.ALAMAT_LENGKAP;
        //                        ltFaktur.KABUPATEN = container.KABUPATEN;
        //                        ltFaktur.KECAMATAN = container.KECAMATAN;
        //                        ltFaktur.KODE_POS = container.KODE_POS;
        //                        ltFaktur.NAMA = container.NAMA;
        //                        ltFaktur.NOMOR = container.NOMOR;
        //                        ltFaktur.NOMOR_TELEPON = container.NOMOR_TELEPON;
        //                        ltFaktur.PROPINSI = container.PROPINSI;
        //                        ltFaktur.RT = container.RT;
        //                        ltFaktur.RW = container.RW;
        //                    }

        //                    headerFaktur = new HeaderFakturOut();

        //                    headerFaktur.FG_PENGGANTI = container.FG_PENGGANTI;
        //                    headerFaktur.FG_UANG_MUKA = 0;
        //                    headerFaktur.FK = "FK";
        //                    headerFaktur.NOMOR_FAKTUR = container.NOMOR_FAKTUR.Replace("-", string.Empty);
        //                    headerFaktur.ID_KETERANGAN_TAMBAHAN = "";
        //                    headerFaktur.JUMLAH_DPP = container.JUMLAH_DPP != null ? (double) container.JUMLAH_DPP : 0;
        //                    headerFaktur.JUMLAH_DPP = Math.Floor((Double)headerFaktur.JUMLAH_DPP);
        //                    headerFaktur.JUMLAH_PPN = container.JUMLAH_PPN != null ? (double) container.JUMLAH_PPN : 0;
        //                    headerFaktur.JUMLAH_PPN = Math.Floor((Double)headerFaktur.JUMLAH_PPN);

        //                    headerFaktur.JUMLAH_PPNBM = 0;
        //                    headerFaktur.KD_JENIS_TRANSAKSI = container.KD_JENIS_TRANSAKSI;
        //                    headerFaktur.MASA_PAJAK = container.TANGGAL_FAKTUR != null ? container.TANGGAL_FAKTUR.Value.Month : 0;
        //                    headerFaktur.NAMA = container.NAMA;
        //                    //string? alamatLengkap = container.ALAMAT_LENGKAP;
        //                    //var newLine = string.Format("\"{0}\"", alamatLengkap);
        //                    headerFaktur.ALAMAT_LENGKAP = getAddress[0].ALAMAT_LENGKAP + " Blok : " + getAddress[0].BLOK + " - Nomor : " + getAddress[0].NOMOR + " RT : " + getAddress[0].RT + " RW : " + getAddress[0].RW + " Kel." + getAddress[0].KECAMATAN + " Kec." + getAddress[0].KELURAHAN + " Kota/Kab." + getAddress[0].KABUPATEN + " " + getAddress[0].PROPINSI + " " + getAddress[0].KODE_POS;
        //                    headerFaktur.NPWP = container.NPWP;
        //                    headerFaktur.TAHUN_PAJAK = container.TANGGAL_FAKTUR != null ? container.TANGGAL_FAKTUR.Value.Year : 0;

        //                    dateValue = container.TANGGAL_FAKTUR != null ? DateOnly.FromDateTime(container.TANGGAL_FAKTUR.Value) : DateOnly.MinValue;
        //                    dateString = dateValue.ToString("dd/MM/yyyy");

        //                    headerFaktur.TANGGAL_FAKTUR = dateString;

        //                    //string inv = container.invNum;
        //                    //string refer = data.Value<JToken>("ObjectID").ToString();
        //                    //string reference = inv + " | " + refer;
        //                    //
        //                    //.REFERENSI = reference;

        //                    headerFaktur.REFERENSI = container.REFERENSI;
        //                    headerFaktur.KODE_DOKUMEN_PENDUKUNG = "";

        //                    csv.WriteRecord<HeaderFakturOut>(headerFaktur);
        //                    csv.NextRecord();
        //                    csv.WriteRecord<LtFakturOut>(ltFaktur);
        //                    csv.NextRecord();

        //                    foreach (PLContainer ofContainer in fakturContainers.Where(x => x.isMasukan == false
        //                                                                                     && x.OF == "OF"
        //                                                                                     && x.refInvNum == container.invNum))
        //                    {
        //                        objekFaktur = new ObjekFakturOut();

        //                        objekFaktur.DPP = ofContainer.DPP != null ? (double) ofContainer.DPP : 0;
        //                        objekFaktur.PPN = ofContainer.PPN != null ? (double)ofContainer.PPN : 0;
        //                        objekFaktur.DISKON = 0;
        //                        objekFaktur.HARGA_SATUAN = ofContainer.HARGA_SATUAN != null ? (double)ofContainer.HARGA_SATUAN : 0;
        //                        objekFaktur.HARGA_TOTAL = ofContainer.HARGA_TOTAL != null ? (double) ofContainer.HARGA_TOTAL : 0;
        //                        objekFaktur.JUMLAH_BARANG = ofContainer.JUMLAH_BARANG != null ? (double)ofContainer.JUMLAH_BARANG : 0;
        //                        objekFaktur.KODE_OBJEK = ofContainer.KODE_OBJEK;
        //                        objekFaktur.NAMA = ofContainer.NAMA_OBJEK;
        //                        objekFaktur.OF = "OF";
        //                        objekFaktur.PPNBM = 0;
        //                        objekFaktur.TARIF_PPNBM = 0;

        //                        csv.WriteRecord<ObjekFakturOut>(objekFaktur);
        //                        csv.NextRecord();
        //                    }

        //                    taxcontext.Database.ExecuteSqlRaw("UPDATE [PLContainer] SET [IsChecked] = 1 WHERE [invNum] = " + container.invNum);
        //                }
        //            }
        //            else
        //            {
        //                csv.WriteHeader<BodyFakturIn>();
        //                csv.NextRecord();

        //                BodyFakturIn fakturIn;

        //                foreach (PLContainer icontainer in fakturContainers.Where(x => x.isMasukan == true))
        //                {
        //                    fakturIn = new BodyFakturIn();

        //                    fakturIn.ALAMAT_LENGKAP = icontainer.ALAMAT_LENGKAP;
        //                    fakturIn.FG_PENGGANTI = "0";
        //                    fakturIn.FM = "FM";
        //                    fakturIn.IS_CREDITABLE = 0;
        //                    fakturIn.JUMLAH_DPP = icontainer.JUMLAH_DPP != null ? (double)icontainer.JUMLAH_DPP : 0;
        //                    fakturIn.JUMLAH_DPP = Math.Floor((Double)fakturIn.JUMLAH_DPP);
        //                    fakturIn.JUMLAH_PPN = icontainer.JUMLAH_PPN != null ? (double)icontainer.JUMLAH_PPN : 0;
        //                    fakturIn.JUMLAH_PPN = Math.Floor((Double)fakturIn.JUMLAH_PPN);
        //                    fakturIn.JUMLAH_PPNBM = 0;
        //                    fakturIn.KD_JENIS_TRANSAKSI = "01";
        //                    fakturIn.MASA_PAJAK = icontainer.TANGGAL_FAKTUR != null ? icontainer.TANGGAL_FAKTUR.Value.Month : 0;
        //                    fakturIn.NAMA = icontainer.NAMA;
        //                    fakturIn.NPWP = icontainer.NPWP;
        //                    fakturIn.TAHUN_PAJAK = icontainer.TANGGAL_FAKTUR != null ? icontainer.TANGGAL_FAKTUR.Value.Year : 0;
        //                    fakturIn.TANGGAL_FAKTUR = icontainer.TANGGAL_FAKTUR != null ? DateOnly.FromDateTime(icontainer.TANGGAL_FAKTUR.Value) : DateOnly.MinValue;
        //                    fakturIn.REFERENSI = icontainer.invNum;
        //                    csv.WriteRecord<BodyFakturIn>(fakturIn);
        //                    csv.NextRecord();
        //                }
        //            }
        //        }
        //    }
        //}

        //public void generateCSV2(MemoryStream stream, DateTime? tanggalDariString, DateTime? tanggalSampaiString, string? kodeCustomerString, bool isOut = true)
        //{
        //    PLContainer eFakturContainer = new PLContainer();

        //    var fakturContainers = taxcontext.PLContainer;
        //    CultureInfo enUS = new CultureInfo("en-US");
        //    DateOnly dateValue;
        //    string dateString;
        //    string id;

        //    using (var writer = new StreamWriter(stream, leaveOpen: true))
        //    {
        //        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture, leaveOpen: true))
        //        {
        //            if (isOut)
        //            {
        //                csv.WriteHeader<HeaderFakturOut>();
        //                csv.NextRecord();
        //                csv.WriteHeader<LtFakturOut>();
        //                csv.NextRecord();
        //                csv.WriteHeader<ObjekFakturOut>();
        //                csv.NextRecord();

        //                LtFakturOut ltFaktur;//ltFaktur = standarLTRow();
        //                HeaderFakturOut headerFaktur;
        //                ObjekFakturOut objekFaktur;

        //                foreach (PLContainer container in fakturContainers.Where(x => x.isMasukan == false && x.OF == null &&
        //                    x.TANGGAL_FAKTUR >= tanggalDariString && x.TANGGAL_FAKTUR <= tanggalSampaiString && x.IsChecked2 == false))
        //                {
        //                    var getAddress = taxcontext.EFakturAddress.Where(a => a.NPWP == container.NPWP).ToList();

        //                    ltFaktur = new LtFakturOut();

        //                    if (getAddress.Count != 0)
        //                    {

        //                        ltFaktur.LT = "1";
        //                        ltFaktur.BLOK = getAddress[0].BLOK;
        //                        ltFaktur.KELURAHAN = getAddress[0].KELURAHAN;
        //                        ltFaktur.NPWP = getAddress[0].NPWP;
        //                        ltFaktur.JALAN = getAddress[0].ALAMAT_LENGKAP;
        //                        ltFaktur.KABUPATEN = getAddress[0].KABUPATEN;
        //                        ltFaktur.KECAMATAN = getAddress[0].KECAMATAN;
        //                        ltFaktur.KODE_POS = getAddress[0].KODE_POS;
        //                        ltFaktur.NAMA = getAddress[0].NAMA;
        //                        ltFaktur.NOMOR = getAddress[0].NOMOR;
        //                        ltFaktur.NOMOR_TELEPON = getAddress[0].NOMOR_TELEPON;
        //                        ltFaktur.PROPINSI = getAddress[0].PROPINSI;
        //                        ltFaktur.RT = getAddress[0].RT;
        //                        ltFaktur.RW = getAddress[0].RW;
        //                    }
        //                    else
        //                    {
        //                        ltFaktur.LT = container.LT;
        //                        ltFaktur.BLOK = container.BLOK;
        //                        ltFaktur.KELURAHAN = container.KELURAHAN;
        //                        ltFaktur.NPWP = container.NPWP;
        //                        ltFaktur.JALAN = container.ALAMAT_LENGKAP;
        //                        ltFaktur.KABUPATEN = container.KABUPATEN;
        //                        ltFaktur.KECAMATAN = container.KECAMATAN;
        //                        ltFaktur.KODE_POS = container.KODE_POS;
        //                        ltFaktur.NAMA = container.NAMA;
        //                        ltFaktur.NOMOR = container.NOMOR;
        //                        ltFaktur.NOMOR_TELEPON = container.NOMOR_TELEPON;
        //                        ltFaktur.PROPINSI = container.PROPINSI;
        //                        ltFaktur.RT = container.RT;
        //                        ltFaktur.RW = container.RW;
        //                    }

        //                    headerFaktur = new HeaderFakturOut();

        //                    headerFaktur.FG_PENGGANTI = container.FG_PENGGANTI;
        //                    headerFaktur.FG_UANG_MUKA = 0;
        //                    headerFaktur.FK = "FK";
        //                    headerFaktur.NOMOR_FAKTUR = container.NOMOR_FAKTUR.Replace("-", string.Empty);
        //                    headerFaktur.ID_KETERANGAN_TAMBAHAN = "";
        //                    headerFaktur.JUMLAH_DPP = container.JUMLAH_DPP != null ? (double)container.JUMLAH_DPP : 0;
        //                    headerFaktur.JUMLAH_DPP = Math.Floor((Double)headerFaktur.JUMLAH_DPP);
        //                    headerFaktur.JUMLAH_PPN = container.JUMLAH_PPN != null ? (double)container.JUMLAH_PPN : 0;
        //                    headerFaktur.JUMLAH_PPN = Math.Floor((Double)headerFaktur.JUMLAH_PPN);

        //                    headerFaktur.JUMLAH_PPNBM = 0;
        //                    headerFaktur.KD_JENIS_TRANSAKSI = container.KD_JENIS_TRANSAKSI;
        //                    headerFaktur.MASA_PAJAK = container.TANGGAL_FAKTUR != null ? container.TANGGAL_FAKTUR.Value.Month : 0;
        //                    headerFaktur.NAMA = container.NAMA;
        //                    //string? alamatLengkap = container.ALAMAT_LENGKAP;
        //                    //var newLine = string.Format("\"{0}\"", alamatLengkap);
        //                    headerFaktur.ALAMAT_LENGKAP = getAddress[0].ALAMAT_LENGKAP + " Blok : " + getAddress[0].BLOK + " - Nomor : " + getAddress[0].NOMOR + " RT : " + getAddress[0].RT + " RW : " + getAddress[0].RW + " Kel." + getAddress[0].KECAMATAN + " Kec." + getAddress[0].KELURAHAN + " Kota/Kab." + getAddress[0].KABUPATEN + " " + getAddress[0].PROPINSI + " " + getAddress[0].KODE_POS;
        //                    headerFaktur.NPWP = container.NPWP;
        //                    headerFaktur.TAHUN_PAJAK = container.TANGGAL_FAKTUR != null ? container.TANGGAL_FAKTUR.Value.Year : 0;

        //                    dateValue = container.TANGGAL_FAKTUR != null ? DateOnly.FromDateTime(container.TANGGAL_FAKTUR.Value) : DateOnly.MinValue;
        //                    dateString = dateValue.ToString("dd/MM/yyyy");

        //                    headerFaktur.TANGGAL_FAKTUR = dateString;

        //                    //string inv = container.invNum;
        //                    //string refer = data.Value<JToken>("ObjectID").ToString();
        //                    //string reference = inv + " | " + refer;
        //                    //
        //                    //.REFERENSI = reference;

        //                    id = container.REFERENSI;
        //                    headerFaktur.REFERENSI = id.Split('|').First();
        //                    headerFaktur.KODE_DOKUMEN_PENDUKUNG = "";

        //                    csv.WriteRecord<HeaderFakturOut>(headerFaktur);
        //                    csv.NextRecord();
        //                    csv.WriteRecord<LtFakturOut>(ltFaktur);
        //                    csv.NextRecord();

        //                    foreach (PLContainer ofContainer in fakturContainers.Where(x => x.isMasukan == false
        //                                                                                     && x.OF == "OF"
        //                                                                                     && x.refInvNum == container.invNum))
        //                    {
        //                        objekFaktur = new ObjekFakturOut();

        //                        objekFaktur.DPP = ofContainer.DPP != null ? (double)ofContainer.DPP : 0;
        //                        objekFaktur.PPN = ofContainer.PPN != null ? (double)ofContainer.PPN : 0;
        //                        objekFaktur.DISKON = 0;
        //                        objekFaktur.HARGA_SATUAN = ofContainer.HARGA_SATUAN != null ? (double)ofContainer.HARGA_SATUAN : 0;
        //                        objekFaktur.HARGA_TOTAL = ofContainer.DPP != null ? (double)ofContainer.DPP : 0; //ofContainer.HARGA_TOTAL != null ? (double)ofContainer.HARGA_TOTAL : 0;
        //                        objekFaktur.JUMLAH_BARANG = ofContainer.JUMLAH_BARANG != null ? (double)ofContainer.JUMLAH_BARANG : 0;
        //                        objekFaktur.KODE_OBJEK = ofContainer.KODE_OBJEK;
        //                        objekFaktur.NAMA = ofContainer.NAMA_OBJEK;
        //                        objekFaktur.OF = "OF";
        //                        objekFaktur.PPNBM = 0;
        //                        objekFaktur.TARIF_PPNBM = 0;

        //                        csv.WriteRecord<ObjekFakturOut>(objekFaktur);
        //                        csv.NextRecord();
        //                    }

        //                    taxcontext.Database.ExecuteSqlRaw("UPDATE [PLContainer] SET [IsChecked2] = 1 WHERE [invNum] = " + container.invNum);
        //                }
        //            }
        //            else
        //            {
        //                csv.WriteHeader<BodyFakturIn>();
        //                csv.NextRecord();

        //                BodyFakturIn fakturIn;

        //                foreach (PLContainer icontainer in fakturContainers.Where(x => x.isMasukan == true))
        //                {
        //                    fakturIn = new BodyFakturIn();

        //                    fakturIn.ALAMAT_LENGKAP = icontainer.ALAMAT_LENGKAP;
        //                    fakturIn.FG_PENGGANTI = "0";
        //                    fakturIn.FM = "FM";
        //                    fakturIn.IS_CREDITABLE = 0;
        //                    fakturIn.JUMLAH_DPP = icontainer.JUMLAH_DPP != null ? (double)icontainer.JUMLAH_DPP : 0;
        //                    fakturIn.JUMLAH_DPP = Math.Floor((Double)fakturIn.JUMLAH_DPP);
        //                    fakturIn.JUMLAH_PPN = icontainer.JUMLAH_PPN != null ? (double)icontainer.JUMLAH_PPN : 0;
        //                    fakturIn.JUMLAH_PPN = Math.Floor((Double)fakturIn.JUMLAH_PPN);
        //                    fakturIn.JUMLAH_PPNBM = 0;
        //                    fakturIn.KD_JENIS_TRANSAKSI = "01";
        //                    fakturIn.MASA_PAJAK = icontainer.TANGGAL_FAKTUR != null ? icontainer.TANGGAL_FAKTUR.Value.Month : 0;
        //                    fakturIn.NAMA = icontainer.NAMA;
        //                    fakturIn.NPWP = icontainer.NPWP;
        //                    fakturIn.TAHUN_PAJAK = icontainer.TANGGAL_FAKTUR != null ? icontainer.TANGGAL_FAKTUR.Value.Year : 0;
        //                    fakturIn.TANGGAL_FAKTUR = icontainer.TANGGAL_FAKTUR != null ? DateOnly.FromDateTime(icontainer.TANGGAL_FAKTUR.Value) : DateOnly.MinValue;
        //                    fakturIn.REFERENSI = icontainer.invNum;
        //                    csv.WriteRecord<BodyFakturIn>(fakturIn);
        //                    csv.NextRecord();
        //                }
        //            }
        //        }
        //    }
        //}

        public static async Task insertFakturNumber(string ParentObjectId, string NoFakturPajak, string token, CookieContainer cookieContainer, string TypeCode = "10011")
        {
            Parameters param = new Parameters();
            Utils utils = new Utils();

            using (HttpClientHandler handler = new HttpClientHandler())
            {
                handler.CookieContainer = cookieContainer;

                IEnumerable<Cookie> responseCookies = cookieContainer.GetCookies(new Uri(param.uriAPI["CustomerInvoice"]));

                using (var client = new HttpClient(handler))
                {
                    var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                    client.DefaultRequestHeaders.Accept.Clear();

                    client.DefaultRequestHeaders.Add("x-csrf-token", token);
                    client.DefaultRequestHeaders.Add("ContentType", "application/json");

                    TextCollection textCollection = new TextCollection();

                    textCollection.ParentObjectID = ParentObjectId;
                    textCollection.Text = NoFakturPajak;
                    textCollection.TypeCode = TypeCode;

                    string json = JsonConvert.SerializeObject(textCollection);
                    StringContent stringContent = new StringContent(json, null, "application/json");

                    var response = await client.PostAsync(param.uriAPI["PostNoFakturOut"], stringContent); // + String.Format("?$filter=ParentObjectID eq '{0}'", ParentObjectId)

                    //PostAsJsonAsync(param.uriAPI["PostNoFakturOut"], textCollection);
                }
            }
        }

        private bool IsDataInDatabase(ReportContext taxcontext, string? ObjectID, string? code, float? amount)
        {
            return taxcontext.PLContainer.Any(pl => pl.ObjectID == ObjectID && pl.ChartOfAccountsItemCode == code && pl.LocalCurrencyAmount == amount);
        }

        private bool IsDataInDatabaseSales(ReportContext taxcontext, string? ObjectID, string? invnum)
        {
            //return taxcontext.SalesContainer.Any(a => a.ObjectID == ObjectID && a.Item_FormattedID == invnum);
            return false;
        }

        public string? populateReportPL(string GLAccString)
        {
            int incNumber = 0;
            string cntData = "";

            Parameters param = new Parameters();
            Utils utils = new Utils();

            string tanggal;
            DateTime date = DateTime.MinValue;

            using (var client = new HttpClient())
            {
                var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                string filter = String.Format("&$filter=startswith(ChartOfAccountsItemCode,'" + GLAccString + "')");

                //if (kodeSupplier == "")
                //{
                //    filter = String.Format("&$filter=TransactionDate ge datetime'{0}' and " +
                //    "TransactionDate le datetime'{1}' and PostingStatusCode eq '3'"
                //    , dariTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"), sampaiTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                //}
                //else
                //{
                //    filter = String.Format("&$filter=TransactionDate ge datetime'{0}' and " +
                //    "TransactionDate le datetime'{1}' and PostingStatusCode eq '3' and " +
                //    "SellerParty/PartyID eq '{2}'", dariTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"),
                //    sampaiTanggal.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"), kodeSupplier);
                //}

                string uriTarget = param.uriAPI["JournalEntry"] + filter;

                var responseTask = client.GetAsync(uriTarget);
                responseTask.Wait();

                var result = responseTask.Result;

                if (!result.IsSuccessStatusCode)
                {
                    throw new Exception();
                }

                var message = result.Content.ReadAsStringAsync();
                message.Wait();

                string jsonRaw = message.Result;
                JArray jsonEnumerableData = utils.parseJson(jsonRaw);

                List<PLContainer> db = new List<PLContainer>();

                foreach (JObject data in jsonEnumerableData)
                {
                    PLContainer pLContainer = new PLContainer();

                    string? ObjectID = data.Value<JToken>("ObjectID")?.ToString();
                    string? code = data.Value<JToken>("ChartOfAccountsItemCode")?.ToString();
                    string? text = data.Value<JToken>("ChartOfAccountsItemCodeText")?.ToString();
                    string? currency = data.Value<JToken>("currencyCode1")?.ToString();

                    if (currency != "USD")
                        continue;

                    float? amount = (float?)data.Value<JToken>("LocalCurrencyAmount");

                    if (!IsDataInDatabase(taxcontext, ObjectID, code, amount))
                    {
                        pLContainer.ObjectID = ObjectID;
                        pLContainer.ChartOfAccountsItemCode = code;
                        pLContainer.ChartOfAccountsItemCodeText = text;
                        pLContainer.Currency = currency;
                        pLContainer.LocalCurrencyAmount = amount;

                        db.Add(pLContainer);

                        incNumber++;
                    }
                    if (incNumber != 0)
                    {
                        cntData = incNumber.ToString() + " new GLAcount has been downloaded.";
                    }
                    else
                    {
                        cntData = "No data downloaded.";
                    }
                }
                taxcontext.PLContainer.AddRange(db);
                taxcontext.SaveChanges();
            }

            return cntData;
        }

        //    public string? populateReportSales(DateOnly tanggalDariString, DateOnly tanggalSampaiString)
        //    {
        //        int incNumber = 0;
        //        string cntData = "";

        //        Parameters param = new Parameters();
        //        Utils utils = new Utils();

        //        string tanggal;
        //        DateTime date = DateTime.MinValue;

        //        using (var client = new HttpClient())
        //        {
        //            var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
        //            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

        //            //string filter = String.Format("&$expand=Item,Item/MaterialIdentification&$filter=TypeCodeText eq 'Customer Invoice' and PostingDate ge datetime'{0}' and PostingDate le datetime'{1}'",
        //            //    tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd"), 
        //            //    tanggalSampaiString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd"));

        //            // string filter = String.Format("&$expand=Item,Item/BusinessPartnerCommon&" +
        //                // "$select=Item/ObjectID,PostingDate,Item/FormattedID,TypeCodeText,Item/ValuationQuantity,Item/LocalCurrencyAmount,Item/LineItemCurrencyAmount,ID,SetOfBooksID,Item/currencyCode," +
        //                // "Item/currencyCode1,Item/ChartOfAccountsItemCode,Item/InternalID,Item/Description,Item/BusinessPartnerCommon,Rate" +
        //                // "&$filter=PostingDate ge datetime'{0}' and PostingDate le datetime'{1}' and TypeCodeText eq 'Customer Invoice'",
        //                // tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"),
        //                // tanggalSampaiString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));

        //            string filter = String.Format("&$expand=Item,Item/BusinessPartnerCommon" +
        //                    "&$filter=PostingDate ge datetime'{0}' and PostingDate le datetime'{1}' and TypeCodeText eq 'Customer Invoice'",
        //                tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"),
        //                tanggalSampaiString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));

        //            //string filter = String.Format("&$expand=CancelledDocument,Item,Item/EntitlementProductCustomerInformation,Item/BusinessPartnerCommon,Item/BusinessPartnerTaxNumber,Item/AddressSnapshot,Item/Item_TaxLedger" +
        //            //    "&$filter=PostingDate ge datetime'{0}' and PostingDate le datetime'{1}' and TypeCodeText eq 'Customer Invoice'",
        //            //    tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"),
        //            //    tanggalSampaiString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));


        //            string uriTarget = param.uriAPI["JournalEntrySales"] + filter;

        //// Get HTTP
        //            var responseTask = client.GetAsync(uriTarget);
        //            responseTask.Wait();

        //            var result = responseTask.Result;

        //            if (!result.IsSuccessStatusCode)
        //            {
        //                throw new Exception();
        //            }

        //            var message = result.Content.ReadAsStringAsync();
        //            message.Wait();

        //            string jsonRaw = message.Result;
        //            JArray jsonEnumerableData = utils.parseJson(jsonRaw);

        //            List<SalesContainer> db = new List<SalesContainer>();

        //            var groupMappings = taxcontext.GroupMapping.ToList();

        //            var custmaster = taxcontext.CustMaster.ToList();

        //// Enumerate - Each element of Journal Entry
        //            foreach (JObject data in jsonEnumerableData)
        //            {
        //                SalesContainer salesContainer = new SalesContainer();

        //                string? ID = data.Value<JToken>("ID")?.ToString();
        //                string? PostingDate = data.Value<JToken>("PostingDate")?.ToString();
        //                if (PostingDate != "")
        //                    date = DateTime.Parse(PostingDate);
        //                //date = DateTime.Parse(PostingDate.Substring(0, 10));

        //                string SetofBooks = data.Value<JToken>("SetOfBooksID")?.ToString();
        //                if (SetofBooks != "USD")
        //                    continue;

        //                decimal? rate = data.Value<decimal?>("Rate");

        //                string? ObjectID = "";
        //                string? InvoiceNum = "";
        //                string? CodeDesc = "";
        //                decimal? AmountUSD = 0;
        //                decimal? AmountIDR = 0;
        //                decimal? VAT = 0;
        //                string? Group = "";
        //                string? term = "";

        //                JArray? Items = data["Item"] as JArray;
        //                if (Items != null)
        //                {
        //                    var filteredItems = Items.Where(item => item.Value<string>("ChartOfAccountsItemCode") == "311101");
        //                    foreach (JObject item in filteredItems)
        //                    {
        //                        ObjectID = item.Value<JToken>("ObjectID")?.ToString();
        //                        InvoiceNum = item.Value<JToken>("FormattedID")?.ToString();
        //                        CodeDesc = item.Value<JToken>("ChartOfAccountsItemCode")?.ToString();
        //                        if (CodeDesc != "311101")
        //                            continue;

        //                        JToken? BusinessPartnerCommon = item?.Value<JToken>("BusinessPartnerCommon");
        //                        string? BusinessPartnerName = BusinessPartnerCommon?.First().Value<JToken>("BusinessPartnerName").ToString();
        //                        decimal? Quantity = (decimal?)item.Value<JToken>("ValuationQuantity");
        //                        if (Quantity < 0)
        //                            Quantity = Quantity * -1;
        //                        string? CodeItem = item.Value<JToken>("InternalID")?.ToString();
        //                        string? DescItem = item.Value<JToken>("Description")?.ToString();
        //                        Group = groupMappings.FirstOrDefault(mapping => mapping.ItemDescription == DescItem)?.GroupType ?? "Other";

        //                        //term = custmaster.FirstOrDefault(x => x.Name == BusinessPartnerName)?.PaymentTerms ?? " ";

        //                        string? ItemText = CodeItem + " - " + DescItem;
        //                        AmountUSD = (decimal?)item.Value<JToken>("LocalCurrencyAmount");
        //                        if (AmountUSD < 0)
        //                            AmountUSD = AmountUSD * -1;
        //                        AmountIDR = (decimal?)item.Value<JToken>("LineItemCurrencyAmount");
        //                        if (AmountIDR < 0)
        //                            AmountIDR = AmountIDR * -1;
        //                        //int? NormalAmountUSD = Convert.ToInt32(AmountUSD.Value);
        //                        //int? NormalQuantity = Convert.ToInt32(Quantity.Value);

        //                        VAT = AmountUSD * 0.11m;

        //                        decimal? AverageTotalAmount = AmountUSD / Quantity;
        //                        if (IsDataInDatabaseSales(taxcontext, ObjectID, InvoiceNum) == false)
        //                        {
        //                            if (salesContainer != null)
        //                            {
        //                                SalesContainer newsalesContainer = new SalesContainer();
        //                                newsalesContainer.JournalID = ID;
        //                                newsalesContainer.ObjectID = ObjectID;
        //                                newsalesContainer.PostingDate = date;
        //                                newsalesContainer.Item_FormattedID = InvoiceNum;
        //                                newsalesContainer.TypeCode = CodeDesc;
        //                                newsalesContainer.ExRate = rate;
        //                                newsalesContainer.TaxRate = rate;
        //                                newsalesContainer.SetofBooks = SetofBooks;
        //                                newsalesContainer.Item_InternalID = CodeItem;
        //                                newsalesContainer.Item_Description = DescItem;
        //                                newsalesContainer.ItemGroup = Group;
        //                                newsalesContainer.BPCommon_BusinessPartnerName = BusinessPartnerName;
        //                                newsalesContainer.Item_ValuationQuantity = Quantity;
        //                                newsalesContainer.AmountUSD = AmountUSD;
        //                                newsalesContainer.AmountIDR = AmountIDR;
        //                                newsalesContainer.VAT = VAT;
        //                                newsalesContainer.TotalAmountUSD = AmountUSD + VAT;
        //                                newsalesContainer.AverageTotalAmount = AverageTotalAmount;

        //                                bool isDuplicate = db.Any(a => a.ObjectID == ObjectID && a.Item_FormattedID == InvoiceNum);
        //                                if (isDuplicate)
        //                                {
        //                                    continue;
        //                                }
        //                                else
        //                                {
        //                                    db.Add(newsalesContainer);
        //                                }
        //                            }
        //                            else
        //                            {
        //                                salesContainer.JournalID = ID;
        //                                salesContainer.ObjectID = ObjectID;
        //                                salesContainer.PostingDate = date;
        //                                salesContainer.Item_FormattedID = InvoiceNum;
        //                                salesContainer.TypeCode = CodeDesc;
        //                                salesContainer.ExRate = rate;
        //                                salesContainer.TaxRate = rate;
        //                                salesContainer.SetofBooks = SetofBooks;
        //                                salesContainer.Item_InternalID = CodeItem;
        //                                salesContainer.Item_Description = DescItem;
        //                                salesContainer.ItemGroup = Group;
        //                                salesContainer.BPCommon_BusinessPartnerName = BusinessPartnerName;
        //                                salesContainer.Item_ValuationQuantity = Quantity;
        //                                salesContainer.AmountUSD = AmountUSD;
        //                                salesContainer.AmountIDR = AmountIDR;
        //                                salesContainer.VAT = VAT;
        //                                salesContainer.TotalAmountUSD = AmountUSD + VAT;
        //                                salesContainer.AverageTotalAmount = AverageTotalAmount;

        //                                bool isDuplicate = db.Any(a => a.ObjectID == ObjectID && a.Item_FormattedID == InvoiceNum);
        //                                if (isDuplicate)
        //                                {
        //                                    continue;
        //                                }
        //                                else
        //                                {
        //                                    db.Add(salesContainer);
        //                                }
        //                            }

        //                        }
        //                    }
        //                }
        //                //if (!IsDataInDatabaseSales(taxcontext, ObjectID))
        //                //{
        //                //    salesContainer.ObjectID = ObjectID;
        //                //    salesContainer.PostingDate = date;
        //                //    salesContainer.InvoiceNum = InvoiceNum;
        //                //    salesContainer.TypeCode = CodeDesc;
        //                //    salesContainer.Item = ItemText;
        //                //    salesContainer.Quantity = Quantity;
        //                //    salesContainer.Amount = Amount;
        //                //    salesContainer.AverageTotalAmount = AverageTotalAmount;

        //                //    db.Add(salesContainer);

        //                //    incNumber++;
        //                //}
        //                incNumber = db.Count;
        //                if (incNumber != 0)
        //                {
        //                    cntData = incNumber.ToString() + " new Sales Data has been downloaded.";
        //                }
        //                else
        //                {
        //                    cntData = "No data downloaded.";
        //                }
        //            }
        //            taxcontext.SalesContainer.AddRange(db);
        //            taxcontext.SaveChanges();
        //        }

        //        return cntData;
        //    }

        public async Task<string> populateReportSales2(DateTime tanggalDari, DateTime tanggalSampai) {

            // Result 
            string result = "";
            // Counter for Journal Entry
            int itemCounter = 0;

            // Generate - Parameter
            Parameters param = new Parameters();

            // Create Auth
            byte[] bAuth = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
            string authString = Convert.ToBase64String(bAuth);

            // Skip - > OData max 100 data
            int skip = 0;


            // uriApi -> API end point
            string uriApi = param.uriAPI["JournalEntrySales"];

            // Filter -> Uri Expansion
            string filter = "&$expand=Item" +
                            "&$filter=PostingDate ge datetime'{0}' and PostingDate le datetime'{1}' and TypeCodeText eq 'Customer Invoice' " +
                            "&$top={2}&$skip={3}";


            // stop -> condition
            bool stop = false;

            // Invoke HttpClient
            int incNumber = 0;
            using (HttpClient client = new HttpClient()) {
                // Set Client Auth
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authString);

                // loop until stop
                while (!stop) {
                    // Uri Target
                    string uriTarget = uriApi + String.Format(filter,
                                                          tanggalDari.ToString("yyyy'-'MM'-'dd'T'00':'00':'00"),
                                                          tanggalSampai.ToString("yyyy'-'MM'-'dd'T'23':'59':'59"),
                                                          100, skip);
                    // Skip -> data amount
                    skip = skip + 100;

                    HttpResponseMessage responseMessage = await client.GetAsync(uriTarget);

                    if (!responseMessage.IsSuccessStatusCode) {
                        // Quit from function
                        // n dispose -> httpClient
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    // A success
                    string jsonRaw = await responseMessage.Content.ReadAsStringAsync();
                    // JsonEnumerable -> JArray
                    JArray? jsonEnumerableData = ((JArray)JObject.Parse(jsonRaw)["d"]["results"]) ?? new JArray();

                    // Inspect jsonEnumerableData len
                    // if len < 100
                    // no more data left to fetch
                    stop = jsonEnumerableData.Count <= 100;


                    foreach (JObject jData in jsonEnumerableData) {

                        // Sales container
                        SalesContainer sc = this.taxcontext.SalesContainer.FirstOrDefault(c => jData.Value<JToken>("ObjectID").ToString().Equals(c.ObjectID)) ?? null;
                        bool addEntrySalesJournal = sc == null; // Condition add new Entry database using .Add
                        bool updateEntrySalesJournal = false;

                        // if addEntrySalesJournal or updateEntrySalesJournal = True
                        // Start parsing
                        if (addEntrySalesJournal) {
                            // if true create new Sales Container Instance
                            sc = new SalesContainer();
                        } else {
                            // If exist check update
                            DateTime? lastChangeSAP = (jData.Value<DateTime?>("LastChangeDateTime") ?? DateTime.Now);
                            // Compare Date to LastChangeDate in DB
                            updateEntrySalesJournal = sc.LastChangeDateTime < lastChangeSAP;
                        }

                        if (addEntrySalesJournal || updateEntrySalesJournal) {
                            // Parsing.ToString()
                            // ID's
                            sc.JournalID = jData.Value<string?>("ID") ?? "";
                            sc.ObjectID = jData.Value<string?>("ObjectID") ?? "";


                            sc.SetofBooks = jData.Value<string?>("SetOfBooksID") ?? "";

                            // Confirmation to Functional Person
                            // Whether default should be assign true or false
                            sc.CancellationDocumentIndicator = jData.Value<bool?>("CancellationDocumentIndicator") ?? false;

                            sc.TypeCode = jData.Value<string?>("TypeCode") ?? "";
                            sc.TypeCodeText = jData.Value<string?>("TypeCodeText") ?? "";

                            sc.Item_FormattedID = jData.Value<JToken>("FormattedID")?.ToString();

                            sc.TaxRate = jData.Value<decimal?>("Rate");


                            sc.PostingDate = jData.Value<DateTime?>("PostingDate") ?? DateTime.MinValue;


                            sc.ExRate = jData.Value<decimal?>("Rate") ?? 0;
                            // sc.TaxRate = sc.ExRate;

                            sc.ObjectNodeTypeCodeText = jData.Value<string?>("ObjectNodeTypeCodeText") ?? "";
                            sc.AccountingClosingStepCodeText = jData.Value<string?>("AccountingClosingStepCodeText") ?? "";

                            sc.CompanyUUID = jData.Value<string?>("CompanyUUID") ?? "";
                            sc.FiscalYearID = jData.Value<string?>("FiscalYearID") ?? "";

                            // Redundance ?? 
                            sc.FiscalYearID1 = jData.Value<string?>("FiscalYearID1") ?? ""; // Redundance ?					
                            sc.ID2 = jData.Value<string?>("ID2") ?? "";

                            sc.Note = jData.Value<string?>("Note") ?? "";
                            sc.OriginalEntryDocumentDate = jData.Value<DateTime?>("OriginalEntryDocumentDate") ?? DateTime.MinValue;

                            sc.OriginalEntryDocumentLegalID = jData.Value<string?>("OriginalEntryDocumentLegalID") ?? "";
                            sc.OriginalEntryDocumentLegalIDTypeCode = jData.Value<string?>("OriginalEntryDocumentLegalIDTypeCode") ?? "";
                            sc.OriginalEntryDocumentLegalIDTypeCodeText = jData.Value<string?>("OriginalEntryDocumentLegalIDTypeCodeText") ?? "";
                            sc.OriginalEntryDocumentPartnerID = jData.Value<string?>("OriginalEntryDocumentPartnerID") ?? "";


                            sc.CreationDateTime = jData.Value<DateTime?>("CreationDateTime") ?? DateTime.MinValue;
                            sc.CreationIdentityUUID = jData.Value<string?>("CreationIdentityUUID") ?? "";
                            sc.LastChangeIdentityUUID = jData.Value<string?>("LastChangeIdentityUUID") ?? "";


                            sc.LastChangeDateTime = jData.Value<DateTime?>("LastChangeDateTime") ?? DateTime.MinValue;
                            sc.UUID = jData.Value<string?>("UUID") ?? "";
                            sc.OriginalEntryDocumentCreationIdentityUUID = jData.Value<string?>("OriginalEntryDocumentCreationIdentityUUID") ?? "";

                            if (addEntrySalesJournal && sc.SetofBooks.Equals("USD")) {
                                this.taxcontext.SalesContainer.Add(sc);
                            } else if (updateEntrySalesJournal && sc.SetofBooks.Equals("USD")) {
                                this.taxcontext.SalesContainer.Update(sc);
                            }

                        }


                        // bool checkItemUpdate = false;
                        // Item Parsing
                        JArray jItemArray = sc.SetofBooks.Equals("USD")
                                ? jData.Value<JArray>("Item") ?? new JArray()
                                : new JArray();



                        // Sales Item
                        // Where ChartOfAccountsItemCode == 311101
                        foreach (JObject itemData in jItemArray.Where(item => item.Value<string>("ChartOfAccountsItemCode") == "311101") ?? new JArray()) {
                            // Check if it exist in DB first
                            // --> 
                            SalesItem salesItem = this.taxcontext.SalesItem.SingleOrDefault(si => si.ObjectID == itemData.Value<string>("ObjectID")) ?? null;

                            bool addSalesItem = false;
                            bool updateSalesItem = false;

                            if (salesItem == null) {
                                // Add 
                                addSalesItem = true;
                                salesItem = new SalesItem();

                            } else {
                                // Update if not null
                                updateSalesItem = true;

                            }

                            if (addSalesItem || updateSalesItem) {

                                salesItem.ObjectID = itemData.Value<string?>("ObjectID") ?? "";
                                salesItem.ParentObjectID = itemData.Value<string?>("ParentObjectID") ?? "";


                                salesItem.ChartOfAccountsCode = itemData.Value<JToken>("ChartOfAccountsCode")?.ToString();
                                salesItem.ChartOfAccountsCodeText = itemData.Value<JToken>("ChartOfAccountsCodeText")?.ToString();

                                salesItem.ChartOfAccountsItemCode = itemData.Value<JToken>("ChartOfAccountsItemCode")?.ToString();
                                salesItem.ChartOfAccountsItemCodeText = itemData.Value<JToken>("ChartOfAccountsItemCodeText")?.ToString();

                                salesItem.ObjectTypeCode = itemData.Value<JToken>("ObjectTypeCode")?.ToString();
                                salesItem.ObjectTypeCodeText = itemData.Value<JToken>("ObjectTypeCodeText")?.ToString();

                                salesItem.ValuationQuantity = (itemData.Value<decimal?>("ValuationQuantity") ?? 0) > 0
                                        ? itemData.Value<decimal?>("ValuationQuantity")
                                        : -1 * itemData.Value<decimal?>("ValuationQuantity");


                                // Get from UOM_Mapping
                                // Remove
                                // uomMapping um = this.taxcontext.uomMapping.SingleOrDefault(u => u.SAP_UOM == (itemData.Value<JToken>("unitCode").ToString()));

                                // if (um == null) {
                                // salesItem.unitCode = itemData.Value<JToken>("unitCode")?.ToString();
                                // salesItem.unitCodeText = itemData.Value<JToken>("unitCodeText")?.ToString();		


                                // } else {
                                // salesItem.unitCode = um.USER_UOM;
                                // salesItem.unitCodeText = um.SAP_Description;	

                                // }


                                salesItem.unitCode = itemData.Value<JToken>("unitCode")?.ToString();
                                salesItem.unitCodeText = itemData.Value<JToken>("unitCodeText")?.ToString();


                                salesItem.LineItemCurrencyAmount = (itemData.Value<decimal?>("LineItemCurrencyAmount") ?? 0) > 0
                                        ? itemData.Value<decimal?>("LineItemCurrencyAmount")
                                        : -1 * itemData.Value<decimal?>("LineItemCurrencyAmount");

                                salesItem.currencyCode = itemData.Value<JToken>("currencyCode")?.ToString();
                                salesItem.currencyCodeText = itemData.Value<JToken>("currencyCodeText")?.ToString();

                                salesItem.LocalCurrencyAmount = (itemData.Value<decimal?>("LocalCurrencyAmount") ?? 0) > 0
                                        ? itemData.Value<decimal?>("LocalCurrencyAmount")
                                        : -1 * itemData.Value<decimal?>("LocalCurrencyAmount");

                                salesItem.AmountUSD = salesItem.LocalCurrencyAmount;

                                salesItem.VAT = salesItem.AmountUSD * 0.11m;
                                salesItem.TotalAmountUSD = salesItem.AmountUSD + salesItem.VAT;
                                salesItem.AverageTotalAmount = salesItem.AmountUSD / salesItem.ValuationQuantity;





                                salesItem.InternalID = itemData.Value<JToken>("InternalID")?.ToString();
                                salesItem.Description = itemData.Value<JToken>("Description")?.ToString();
                                salesItem.ItemGroup = this.taxcontext.GroupMapping.FirstOrDefault(mapping => mapping.ItemDescription == salesItem.Description)?.GroupType ?? "Other";

                                salesItem.DebitCreditCode = itemData.Value<JToken>("DebitCreditCode")?.ToString();
                                salesItem.DebitCreditCodeText = itemData.Value<JToken>("DebitCreditCodeText")?.ToString();



                            }


                            if (addSalesItem) {
                                this.taxcontext.SalesItem.Add(salesItem);
                            } else if (updateSalesItem) {

                                this.taxcontext.SalesItem.Update(salesItem);
                            }


                        }

                    }


                }

                this.taxcontext.SaveChanges();





            }





            taxcontext.SaveChanges();




            if (incNumber != 0) {
                result = incNumber.ToString() + " new Sales Data has been downloaded.";
            }
            else
            {
                result = "No data downloaded.";
            }


            return result;
        }

        private bool IsDataInDatabaseCustomer(ReportContext taxcontext, string? Name)
        {
            return taxcontext.CustMaster.Any(pl => pl.BusinessPartnerName == Name);
        }

        public string UpdateCustomerMasters(bool overwriteAll = false)
        {
            int incNumber = 0;
            string cntData = "";

            Parameters param = new Parameters();
            Utils utils = new Utils();

            using (var client = new HttpClient())
            {
                var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                int top = 100; // Number of records to retrieve in each request
                int skip = 0; // Number of records to skip

                bool moreRecords = true;
                DateTime date = DateTime.MinValue;
                DateTime CurrentDate = DateTime.Now;


                List<CustMaster> db = new List<CustMaster>();

                while (moreRecords)
                {
                    string filter = String.Format("&$expand=TaxNumber,TaxExemption,BankDetails,EmployeeResponsible,Note,Identification,Common,AddressInformation,AddressInformation/CommunicationPreference,AddressInformation/WebSite," +
                        "AddressInformation/MobilePhone,AddressInformation/Facsimile,AddressInformation/Email" +
                        ",AddressInformation/PostalAddress,AddressInformation/ConventionalPhone,AddressInformation/AddressUsage,AddressInformation/AddressUsage/Customer,AddressInformation/FormattedAddress,TaxNumber,SalesArrangementSalesArrangement" +
                        ",AddressSnapshot,AddressSnapshot/AddressSnapshotPostalAddress" +
                        "&$top={0}&$skip={1}", top, skip);
                    string uriTarget = param.uriAPI["CustomerMaster"] + filter;

                    var responseTask = client.GetAsync(uriTarget);
                    responseTask.Wait();

                    var result = responseTask.Result;

                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    var message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

                    if (jsonEnumerableData.Count == 0)
                    {
                        moreRecords = false;
                        continue;
                    }

                    foreach (JObject data in jsonEnumerableData)
                    {
                        CustMaster customermaster = new CustMaster();
                        string? ObjectID = data.Value<JToken>("ObjectID")?.ToString();
                        string? UUID = data.Value<JToken>("UUID")?.ToString();
                        string? InternalID = data.Value<JToken>("InternalID")?.ToString();
                        string? CategoryCode = data.Value<JToken>("CategoryCode")?.ToString();
                        string? CategoryCodeText = data.Value<JToken>("CategoryCodeText")?.ToString();
                        string? LifeCycleStatusCode = data.Value<JToken>("LifeCycleStatusCode")?.ToString();
                        string? LifeCycleStatusCodeText = data.Value<JToken>("LifeCycleStatusCodeText")?.ToString();
                        string? ABCClassificationCode = data.Value<JToken>("ABCClassificationCode")?.ToString();
                        string? ABCClassificationCodeText = data.Value<JToken>("ABCClassificationCodeText")?.ToString();
                        string? IndustrialSectorCode = data.Value<JToken>("IndustrialSectorCode")?.ToString();
                        string? IndustrialSectorCodeText = data.Value<JToken>("IndustrialSectorCodeText")?.ToString();
                        string? NielsenID = data.Value<JToken>("NielsenID")?.ToString();
                        string? NielsenIDText = data.Value<JToken>("NielsenIDText")?.ToString();
                        string? OrderBlockingReasonCode = data.Value<JToken>("OrderBlockingReasonCode")?.ToString();
                        string? OrderBlockingReasonCodeText = data.Value<JToken>("OrderBlockingReasonCodeText")?.ToString();
                        string? FulfilmentBlockingReasonCode = data.Value<JToken>("FulfilmentBlockingReasonCode")?.ToString();
                        string? FulfilmentBlockingReasonCodeText = data.Value<JToken>("FulfilmentBlockingReasonCodeText")?.ToString();
                        string? InvoicingBlockingReasonCode = data.Value<JToken>("InvoicingBlockingReasonCode")?.ToString();
                        string? InvoicingBlockingReasonCodeText = data.Value<JToken>("InvoicingBlockingReasonCodeText")?.ToString();
                        string? BusinessPartnerFormattedName = data.Value<JToken>("BusinessPartnerFormattedName")?.ToString();
                        string? SortingFormattedName = data.Value<JToken>("SortingFormattedName")?.ToString();
                        string? ContactAllowedCode = data.Value<JToken>("ContactAllowedCode")?.ToString();
                        string? ContactAllowedCodeText = data.Value<JToken>("ContactAllowedCodeText")?.ToString();
                        string? LegalCompetenceIndicator = data.Value<JToken>("LegalCompetenceIndicator")?.ToString();
                        string? CompanyLegalFormCode = data.Value<JToken>("CompanyLegalFormCode")?.ToString();
                        string? CompanyLegalFormCodeText = data.Value<JToken>("CompanyLegalFormCodeText")?.ToString();
                        string? OrganisationFirstLineName = data.Value<JToken>("OrganisationFirstLineName")?.ToString();
                        string? OrganisationSecondLineName = data.Value<JToken>("OrganisationSecondLineName")?.ToString();
                        string? PersonFormOfAddressCode = data.Value<JToken>("PersonFormOfAddressCode")?.ToString();
                        string? PersonFormOfAddressCodeText = data.Value<JToken>("PersonFormOfAddressCode")?.ToString();
                        string? PersonAcademicTitleCode = data.Value<JToken>("PersonAcademicTitleCode")?.ToString();
                        string? PersonAcademicTitleCodeText = data.Value<JToken>("PersonAcademicTitleCodeText")?.ToString();
                        string? PersonGivenName = data.Value<JToken>("PersonGivenName")?.ToString();
                        string? PersonMiddleName = data.Value<JToken>("PersonMiddleName")?.ToString();
                        string? PersonFamilyName = data.Value<JToken>("PersonFamilyName")?.ToString();
                        string? PersonBirthName = data.Value<JToken>("PersonBirthName")?.ToString();
                        string? PersonNickName = data.Value<JToken>("PersonNickName")?.ToString();
                        string? PersonGenderCode = data.Value<JToken>("PersonGenderCode")?.ToString();
                        string? PersonGenderCodeText = data.Value<JToken>("PersonGenderCodeText")?.ToString();
                        DateTime? PersonBirthDate = data.Value<DateTime?>("PersonBirthDate");
                        string? PersonProfessionCode = data.Value<JToken>("PersonProfessionCode")?.ToString();
                        string? PersonProfessionCodeText = data.Value<JToken>("PersonProfessionCodeText")?.ToString();
                        string? PersonCommunicationLanguageCode = data.Value<JToken>("PersonCommunicationLanguageCode")?.ToString();
                        string? PersonCommunicationLanguageCodeText = data.Value<JToken>("PersonCommunicationLanguageCodeText")?.ToString();
                        DateTime? CreationDateTime = data.Value<DateTime?>("CreationDateTime");

                        DateTime? ChangeDate = data.Value<DateTime?>("LastChangeDateTime");
                        //Get Day,Month,Year
                        int? LastModifiedDate = data.Value<DateTime?>("LastChangeDateTime")?.Day;
                        int? LastModifiedMonth = data.Value<DateTime?>("LastChangeDateTime")?.Month;
                        int? LastModifiedYear = data.Value<DateTime?>("LastChangeDateTime")?.Year;

                        string? VerbalCommunicationLanguageCode = data.Value<JToken>("VerbalCommunicationLanguageCode")?.ToString();
                        string? VerbalCommunicationLanguageCodeText = data.Value<JToken>("VerbalCommunicationLanguageCodeText")?.ToString();
                        string? BusinessPartnerName = data.Value<JToken>("BusinessPartnerName")?.ToString();

                        //Address Info
                        JArray addressInfo = data.Value<JArray>("AddressInformation");
                        string? ObjectIDAddress = addressInfo.First().Value<JToken>("ObjectID").ToString();
                        string? ParentObjectIDAddress = addressInfo.First().Value<JToken>("ParentObjectID").ToString();

                        //Address Info -> Address Usage
                        JToken AddressUsage = addressInfo?.First().Value<JToken>("AddressUsage");
                        string? ObjectIDAddressUsage = "";
                        string? ParentObjectIDAddressUsage = "";
                        string? AddressUsageCodeAddressUsage = "";
                        string? AddressUsageCodeTextAddressUsage = "";
                        string? ObjectIDCustomer = "";
                        string? UUIDCustomer = "";
                        string? InternalIDCustomer = "";
                        string? CategoryCodeCustomer = "";
                        string? CategoryCodeTextCustomer = "";
                        string? LifeCycleStatusCodeCustomer = "";
                        string? LifeCycleStatusCodeTextCustomer = "";
                        string? FormattedPartnerNameCustomer = "";
                        string? SortingFormattedNameCustomer = "";
                        string? OrganisationFirstLineNameCustomer = "";
                        string? OrganisationSecondLineNameCustomer = "";
                        DateTime? CreationDateTimeCustomer = DateTime.MinValue;
                        DateTime? LastChangeDateTimeCustomer = DateTime.MinValue;
                        string? BusinessPartnerNameCustomer = ""; ;
                        foreach (JObject address2 in AddressUsage)
                        {
                            if (address2.Count < 2)
                                continue;
                            ObjectIDAddressUsage = address2?.Value<JToken>("ObjectID").ToString();
                            ParentObjectIDAddressUsage = address2?.Value<JToken>("ParentObjectID").ToString();
                            AddressUsageCodeAddressUsage = address2?.Value<JToken>("AddressUsageCode").ToString();
                            AddressUsageCodeTextAddressUsage = address2?.Value<JToken>("AddressUsageCodeText").ToString();
                            JToken CustomerArray = address2?.Value<JToken>("Customer");
                            ObjectIDCustomer = CustomerArray?.Value<JToken>("ObjectID")?.ToString();
                            UUIDCustomer = CustomerArray?.Value<JToken>("UUID")?.ToString();
                            InternalIDCustomer = CustomerArray?.Value<JToken>("InternalID")?.ToString();
                            CategoryCodeCustomer = CustomerArray?.Value<JToken>("CategoryCode")?.ToString();
                            CategoryCodeTextCustomer = CustomerArray?.Value<JToken>("CategoryCodeText")?.ToString();
                            LifeCycleStatusCodeCustomer = CustomerArray?.Value<JToken>("LifeCycleStatusCode")?.ToString();
                            LifeCycleStatusCodeTextCustomer = CustomerArray?.Value<JToken>("LifeCycleStatusCodeText")?.ToString();
                            FormattedPartnerNameCustomer = CustomerArray?.Value<JToken>("BusinessPartnerFormattedName")?.ToString();
                            SortingFormattedNameCustomer = CustomerArray?.Value<JToken>("SortingFormattedName")?.ToString();
                            OrganisationFirstLineNameCustomer = CustomerArray?.Value<JToken>("OrganisationFirstLineName")?.ToString();
                            OrganisationSecondLineNameCustomer = CustomerArray?.Value<JToken>("OrganisationSecondLineName")?.ToString();
                            CreationDateTimeCustomer = CustomerArray?.Value<DateTime>("CreationDateTime");
                            LastChangeDateTimeCustomer = CustomerArray?.Value<DateTime>("LastChangeDateTime");
                            BusinessPartnerNameCustomer = CustomerArray?.Value<JToken>("BusinessPartnerName")?.ToString();
                        }


                        //Address Info -> Postal Address
                        JToken address = addressInfo?.First().Value<JToken>("PostalAddress");
                        string? ObjectIDPostalAddress = address?.Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? ParentObjectIDPostalAddress = address?.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                        string? CountryCodePostalAddress = address?.Value<JToken>("CountryCode")?.ToString() ?? " ";
                        string? CountryCodeTextPostalAddress = address?.Value<JToken>("CountryCodeText")?.ToString() ?? " ";
                        string? CareOfNamePostalAddress = address?.Value<JToken>("CareOfName")?.ToString() ?? " ";
                        string? StreetPostalCodePostalAddress = address?.Value<JToken>("StreetPostalCode")?.ToString() ?? " ";
                        string? StreetPrefixNamePostalAddress = address?.Value<JToken>("StreetPrefixName")?.ToString() ?? " ";
                        string? StreetNamePostalAddress = address?.Value<JToken>("StreetName")?.ToString() ?? " ";
                        string? StreetSuffixNamePostalAddress = address?.Value<JToken>("StreetSuffixName")?.ToString() ?? " ";
                        string? StreetAdditionalSuffixNamePostalAddress = address?.Value<JToken>("AdditionalStreetSuffixName")?.ToString() ?? "";
                        string? HouseIDPostalAddress = address?.Value<JToken>("HouseID")?.ToString() ?? " ";
                        string? CityNamePostalAddress = address?.Value<JToken>("CityName")?.ToString() ?? " ";
                        string? DifferentCityNamePostalAddress = address?.Value<JToken>("DifferentCityName")?.ToString() ?? " ";
                        string? RegionCodePostalAddress = address?.Value<JToken>("RegionCode")?.ToString() ?? " ";
                        string? RegionCodeTextPostalAddress = address?.Value<JToken>("RegionCodeText")?.ToString() ?? " ";
                        string? CountyNamePostalAddress = address?.Value<JToken>("CountyName")?.ToString() ?? " ";
                        string? DistrictNamePostalAddress = address?.Value<JToken>("DistrictName")?.ToString() ?? " ";
                        string? TaxJurisdictionCodePostalAddress = address?.Value<JToken>("TaxJurisdictionCode")?.ToString() ?? " ";
                        string? TaxJurisdictionCodeTextPostalAddress = address?.Value<JToken>("TaxJurisdictionCodeText")?.ToString() ?? " ";
                        string? TimeZoneCodePostalAddress = address?.Value<JToken>("TimeZoneCode")?.ToString() ?? " ";
                        string? TimeZoneCodeTextPostalAddress = address?.Value<JToken>("TimeZoneCodeText")?.ToString() ?? " ";
                        string? CompanyPostalCodePostalAddress = address?.Value<JToken>("CompanyPostalCode")?.ToString() ?? " ";
                        string? POBoxIDPostalAddress = address?.Value<JToken>("POBoxID")?.ToString() ?? " ";
                        string? POBoxPostalCodePostalAddress = address?.Value<JToken>("POBoxPostalCode")?.ToString() ?? " ";
                        string? POBoxDeviatingCountryCodePostalAddress = address?.Value<JToken>("POBoxDeviatingCountryCode")?.ToString() ?? " ";
                        string? POBoxDeviatingCountryCodeTextPostalAddress = address?.Value<JToken>("POBoxDeviatingCountryCodeText")?.ToString() ?? " ";
                        string? POBoxDeviatingRegionCodePostalAddress = address?.Value<JToken>("POBoxDeviatingRegionCode")?.ToString() ?? " ";
                        string? POBoxDeviatingRegionCodeTextPostalAddress = address?.Value<JToken>("POBoxDeviatingRegionCodeText")?.ToString() ?? " ";
                        string? POBoxDeviatingCityNamePostalAddress = address?.Value<JToken>("POBoxDeviatingCityName")?.ToString() ?? " ";

                        //Tax Number
                        JArray Taxnumber = data.Value<JArray>("TaxNumber");
                        string? ObjectIDTaxNumber = "";
                        string? ParentObjectIDTaxNumber = "";
                        string? CountryCodeTaxNumber = "";
                        string? CountryCodeTextTaxNumber = "";
                        string? TaxNumberTypeCodeTaxNumber = "";
                        string? TaxNumberTypeCodeTextTaxNumber = "";
                        string? TaxNumberIDTaxNumber = "";
                        if (Taxnumber.Count > 0)
                        {
                            ObjectIDTaxNumber = Taxnumber?.First().Value<JToken>("ObjectID")?.ToString() ?? " ";
                            ParentObjectIDTaxNumber = Taxnumber?.First().Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            CountryCodeTaxNumber = Taxnumber?.First().Value<JToken>("CountryCode")?.ToString() ?? " ";
                            CountryCodeTextTaxNumber = Taxnumber?.First().Value<JToken>("CountryCodeText")?.ToString() ?? " ";
                            TaxNumberTypeCodeTaxNumber = Taxnumber?.First().Value<JToken>("TaxNumberTypeCode")?.ToString() ?? " ";
                            TaxNumberTypeCodeTextTaxNumber = Taxnumber?.First().Value<JToken>("TaxNumberTypeCodeText")?.ToString() ?? " ";
                            TaxNumberIDTaxNumber = Taxnumber?.First().Value<JToken>("TaxNumberID")?.ToString() ?? " ";
                            if (TaxNumberIDTaxNumber == "" || TaxNumberIDTaxNumber.Length < 2)
                                TaxNumberIDTaxNumber = "00.000.000.0-000.000";
                        }


                        //Tax Exemption -> Emang kosong

                        //Bank Details
                        JArray BankDetail = data.Value<JArray>("BankDetails");
                        string? ObjectIDBankDetail = " ";
                        string? ParentObjectIDBankDetail = " ";
                        string? IDBankDetail = " ";
                        string? BankInternalIDBankDetail = " ";
                        string? BankAccountIDCheckDigitValueBankDetail = " ";
                        string? BankAccountTypeCodeBankDetail = " ";
                        string? BankAccountTypeCodeTextBankDetail = " ";
                        string? BankAccountHolderNameBankDetail = " ";
                        string? BankAccountStandardIDBankDetail = " ";
                        string? BankAccountID = " ";
                        DateTime? StartDateBankDetail = DateTime.MinValue;
                        DateTime? EndDateBankDetail = DateTime.MinValue;
                        string? BankDirectoryEntryUUIDBankDetail = " ";
                        string? BankGroupCodeBankDetail = " ";
                        string? BankGroupCodeTextBankDetail = " ";
                        string? BankFormattedNameBankDetail = " ";
                        string? BankStandardIDBankDetail = " ";
                        string? BankCityNameBankDetail = " ";
                        string? BankCountryCodeBankDetail = " ";
                        string? BankCountryCodeTextBankDetail = " ";

                        if (BankDetail.Count > 0)
                        {
                            ObjectIDBankDetail = BankDetail?.First().Value<JToken>("ObjectID")?.ToString() ?? " ";
                            ParentObjectIDBankDetail = BankDetail?.First().Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            IDBankDetail = BankDetail?.First().Value<JToken>("ID")?.ToString() ?? " ";
                            BankAccountID = BankDetail?.First().Value<JToken>("BankAccountID")?.ToString() ?? " ";
                            BankInternalIDBankDetail = BankDetail?.First().Value<JToken>("BankInternalID")?.ToString() ?? " ";
                            BankAccountIDCheckDigitValueBankDetail = BankDetail?.First().Value<JToken>("BankAccountIDCheckDigitValue")?.ToString() ?? " ";
                            BankAccountTypeCodeBankDetail = BankDetail?.First().Value<JToken>("BankAccountTypeCode")?.ToString() ?? " ";
                            BankAccountTypeCodeTextBankDetail = BankDetail?.First().Value<JToken>("BankAccountTypeCodeText")?.ToString() ?? " ";
                            BankAccountHolderNameBankDetail = BankDetail?.First().Value<JToken>("BankAccountHolderName")?.ToString() ?? " ";
                            BankAccountStandardIDBankDetail = BankDetail?.First().Value<JToken>("BankAccountStandardID")?.ToString() ?? " ";
                            StartDateBankDetail = BankDetail?.First().Value<DateTime?>("StartDate");
                            EndDateBankDetail = BankDetail?.First().Value<DateTime?>("EndDate");
                            BankDirectoryEntryUUIDBankDetail = BankDetail?.First().Value<JToken>("BankDirectoryEntryUUID")?.ToString();
                            BankGroupCodeBankDetail = BankDetail?.First().Value<JToken>("BankGroupCode")?.ToString();
                            BankGroupCodeTextBankDetail = BankDetail?.First().Value<JToken>("BankGroupCodeText")?.ToString();
                            BankFormattedNameBankDetail = BankDetail?.First().Value<JToken>("BankFormattedName")?.ToString();
                            BankStandardIDBankDetail = BankDetail?.First().Value<JToken>("BankStandardID")?.ToString();
                            BankCityNameBankDetail = BankDetail?.First().Value<JToken>("BankCityName")?.ToString();
                            BankCountryCodeBankDetail = BankDetail?.First().Value<JToken>("BankCountryCode")?.ToString();
                            BankCountryCodeTextBankDetail = BankDetail?.First().Value<JToken>("BankCountryCodeText")?.ToString();
                        }


                        //EmployeeResponsible -> Kosong

                        //Note -> Kosong

                        //Identification -> Kosong

                        //Common
                        JArray Common = data.Value<JArray>("Common");
                        string? ObjectIDCommon = "";
                        string? ParentObjectIDCommon = "";
                        string? VerbalCommunicationLanguageCodeCommon = "";
                        string? VerbalCommunicationLanguageCodeTextCommon = "";
                        string? ContactAllowedCodeCommon = "";
                        string? ContactAllowedCodeTextCommon = "";
                        string? BusinessPartnerFormattedNameCommon = "";
                        string? SortingFormattedNameCommon = "";
                        string? BusinessPartnerNameCommon = "";
                        string? LegalCompetenceIndicatorCommon = "";
                        string? ScriptCodeCommon = "";
                        string? ScriptCodeTextCommon = "";
                        string? FormOfAddressCodeCommon = "";
                        string? FormOfAddressCodeTextCommon = "";
                        string? NickNameCommon = "";
                        string? NameFormatCountryCodeCommon = "";
                        string? NameFormatCountryCodeTextCommon = "";
                        string? MiddleNameCommon = "";
                        string? GivenNameCommon = "";
                        string? FamilyNameCommon = "";
                        string? BirthNameCommon = "";
                        string? AcademicTitleCodeCommon = "";
                        string? AcademicTitleCodeTextCommon = "";
                        DateTime? BirthDateCommon = DateTime.MinValue;
                        string? GenderCodeCommon = "";
                        string? GenderCodeTextCommon = "";
                        string? CompanyLegalFormCodeCommon = "";
                        string? CompanyLegalFormCodeTextCommon = "";
                        string? SecondLineNameCommon = "";
                        string? FirstLineNameCommon = "";
                        if (Common.Count > 0)
                        {
                            ObjectIDCommon = Common.First().Value<JToken>("ObjectID")?.ToString() ?? " ";
                            ParentObjectIDCommon = Common.First().Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            VerbalCommunicationLanguageCodeCommon = Common.First().Value<JToken>("VerbalCommunicationLanguageCode")?.ToString() ?? " ";
                            VerbalCommunicationLanguageCodeTextCommon = Common.First().Value<JToken>("VerbalCommunicationLanguageCodeText")?.ToString() ?? " ";
                            ContactAllowedCodeCommon = Common.First().Value<JToken>("ContactAllowedCode")?.ToString() ?? " ";
                            ContactAllowedCodeTextCommon = Common.First().Value<JToken>("ContactAllowedCodeText")?.ToString() ?? " ";
                            BusinessPartnerFormattedNameCommon = Common.First().Value<JToken>("BusinessPartnerFormattedName")?.ToString() ?? " ";
                            SortingFormattedNameCommon = Common.First().Value<JToken>("SortingFormattedName")?.ToString() ?? " ";
                            BusinessPartnerNameCommon = Common.First().Value<JToken>("BusinessPartnerName")?.ToString() ?? " ";
                            LegalCompetenceIndicatorCommon = Common.First().Value<JToken>("LegalCompetenceIndicator")?.ToString() ?? " ";
                            ScriptCodeCommon = Common.First().Value<JToken>("ScriptCode")?.ToString() ?? " ";
                            ScriptCodeTextCommon = Common.First().Value<JToken>("ScriptCodeText")?.ToString() ?? " ";
                            FormOfAddressCodeCommon = Common.First().Value<JToken>("FormOfAddressCode")?.ToString() ?? " ";
                            FormOfAddressCodeTextCommon = Common.First().Value<JToken>("FormOfAddressCodeText")?.ToString() ?? " ";
                            NickNameCommon = Common.First().Value<JToken>("NickName")?.ToString() ?? " ";
                            NameFormatCountryCodeCommon = Common.First().Value<JToken>("NameFormatCountryCode")?.ToString() ?? " ";
                            NameFormatCountryCodeTextCommon = Common.First().Value<JToken>("NameFormatCountryCodeText")?.ToString() ?? " ";
                            MiddleNameCommon = Common.First().Value<JToken>("MiddleName")?.ToString() ?? " ";
                            GivenNameCommon = Common.First().Value<JToken>("GivenName")?.ToString() ?? " ";
                            FamilyNameCommon = Common.First().Value<JToken>("FamilyName")?.ToString() ?? " ";
                            BirthNameCommon = Common.First().Value<JToken>("BirthName")?.ToString() ?? " ";
                            AcademicTitleCodeCommon = Common.First().Value<JToken>("AcademicTitleCode")?.ToString() ?? " ";
                            AcademicTitleCodeTextCommon = Common.First().Value<JToken>("AcademicTitleCodeText")?.ToString() ?? " ";
                            BirthDateCommon = Common.First().Value<DateTime?>("BirthDate") ?? DateTime.MinValue;
                            GenderCodeCommon = Common.First().Value<JToken>("GenderCode")?.ToString() ?? " ";
                            GenderCodeTextCommon = Common.First().Value<JToken>("GenderCodeText")?.ToString() ?? " ";
                            CompanyLegalFormCodeCommon = Common.First().Value<JToken>("CompanyLegalFormCode")?.ToString() ?? " ";
                            CompanyLegalFormCodeTextCommon = Common.First().Value<JToken>("CompanyLegalFormCodeText")?.ToString() ?? " ";
                            SecondLineNameCommon = Common.First().Value<JToken>("SecondLineName")?.ToString() ?? " ";
                            FirstLineNameCommon = Common.First().Value<JToken>("FirstLineName")?.ToString() ?? " ";
                        }

                        //SalesArrangementSalesArrangement
                        JArray SalesArrangement = data.Value<JArray>("SalesArrangementSalesArrangement");
                        string test = "";
                        string? PaymentTermText = "";
                        string? PaymentTermCode = "";
                        JToken salesarrangement = data.Value<JToken>("SalesArrangementSalesArrangement");
                        if (salesarrangement.Count() > 0)
                        {
                            PaymentTermCode = salesarrangement?.First()?.Value<JToken>("CashDiscountTermsCode").ToString() ?? " ";
                            PaymentTermText = salesarrangement?.First()?.Value<JToken>("CashDiscountTermsCodeText").ToString() ?? " ";
                        }


                        //Contact Person
                        string? contactPerson = "";
                        string? FormattedcontactPerson = "";
                        JToken? ConventionalPhone = addressInfo?.First().Value<JToken>("ConventionalPhone") ?? " ";
                        if (ConventionalPhone.Count() > 0)
                        {
                            contactPerson = ConventionalPhone?.Value<JToken>("NormalisedNumberDescription")?.ToString() ?? " ";
                            FormattedcontactPerson = ConventionalPhone?.Value<JToken>("FormattedNumberDescription")?.ToString() ?? " ";
                        }

                        //Facsimile
                        string? Facsimile = "";
                        string? FormattedFacsimile = "";
                        JToken? Fax = addressInfo?.First().Value<JToken>("Facsimile") ?? " ";
                        if (Fax.Count() > 0)
                        {
                            Facsimile = Fax?.Value<JToken>("NormalisedNumberDescription")?.ToString() ?? " ";
                            FormattedFacsimile = Fax?.Value<JToken>("FormattedNumberDescription")?.ToString() ?? " ";
                        }

                        //Email
                        JToken? Email = addressInfo?.First().Value<JToken>("Email") ?? " ";
                        string? NormalisedURIEmail = "";
                        string? URI = "";
                        if (Email.Count() > 0)
                        {
                            NormalisedURIEmail = Email?.Value<JToken>("NormalisedURI")?.ToString() ?? " ";
                            URI = Email?.Value<JToken>("URI")?.ToString() ?? " ";
                        }

                        JToken? AddressSnapshot = data.Value<JToken>("AddressSnapshot") ?? null;
                        JToken? AS_PostalAddress = AddressSnapshot.Value<JToken>("AddressSnapshotPostalAddress") ?? null;
                        string? AS_PA_StreetName = "";
                        string? AS_PA_StreetSuffixName = "";
                        string? AS_PA_ADSStreetSuffixName = "";
                        string? AS_PA_PostalCode = "";
                        if (AS_PostalAddress != null)
                        {
                            AS_PA_StreetName = AS_PostalAddress.FirstOrDefault().Value<string>("StreetName") ?? " ";
                            AS_PA_StreetSuffixName = AS_PostalAddress.FirstOrDefault().Value<string>("StreetSuffixName") ?? " ";
                            AS_PA_ADSStreetSuffixName = AS_PostalAddress.FirstOrDefault().Value<string>("AdditionalStreetSuffixName") ?? " ";
                            AS_PA_PostalCode = AS_PostalAddress.FirstOrDefault().Value<string>("StreetPostalCode") ?? " ";
                        }

                        //string fullAddress = $"{StreetNamePostalAddress} {StreetSuffixNamePostalAddress}";

                        string email = getCustomerEmail(client, param, utils, ObjectIDAddress);

                        var existingCustomer = taxcontext.CustMaster.SingleOrDefault(c => c.InternalID == InternalID);

                        int CurrentDay = CurrentDate.Day;
                        int CurrentMonth = CurrentDate.Month;
                        int CurrentYear = CurrentDate.Year;


                        var UpdateFlag = 0;
                        //if (LastModifiedDate == CurrentDay && LastModifiedMonth == CurrentMonth && LastModifiedYear == CurrentYear)
                            UpdateFlag = 1;

                        if (existingCustomer != null)
                        {
                            if (UpdateFlag == 1)
                            {
                                existingCustomer.ObjectID = ObjectID;
                                existingCustomer.UUID = UUID;
                                existingCustomer.InternalID = InternalID;
                                existingCustomer.Bank_Code = "TBMZU";
                                existingCustomer.CategoryCode = CategoryCode;
                                existingCustomer.CategoryCodeText = CategoryCodeText;
                                existingCustomer.LifeCycleStatusCode = LifeCycleStatusCode;
                                existingCustomer.LifeCycleStatusCodeText = LifeCycleStatusCodeText;
                                existingCustomer.ABCClassificationCode = ABCClassificationCode;
                                existingCustomer.ABCClassificationCodeText = ABCClassificationCodeText;
                                existingCustomer.IndustrialSectorCode = IndustrialSectorCode;
                                existingCustomer.IndustrialSectorCodeText = IndustrialSectorCodeText;
                                existingCustomer.NielsenID = NielsenID;
                                existingCustomer.NielsenIDText = NielsenIDText;
                                existingCustomer.OrderBlockingReasonCode = OrderBlockingReasonCode;
                                existingCustomer.OrderBlockingReasonCodeText = OrderBlockingReasonCodeText;
                                existingCustomer.FulfilmentBlockingReasonCode = FulfilmentBlockingReasonCode;
                                existingCustomer.FulfilmentBlockingReasonCodeText = FulfilmentBlockingReasonCodeText;
                                existingCustomer.InvoicingBlockingReasonCode = InvoicingBlockingReasonCode;
                                existingCustomer.InvoicingBlockingReasonCodeText = InvoicingBlockingReasonCodeText;
                                existingCustomer.BusinessPartnerFormattedName = BusinessPartnerFormattedName;
                                existingCustomer.SortingFormattedName = SortingFormattedName;
                                existingCustomer.ContactAllowedCode = ContactAllowedCode;
                                existingCustomer.ContactAllowedCodeText = ContactAllowedCodeText;
                                existingCustomer.LegalCompetenceIndicator = LegalCompetenceIndicator;
                                existingCustomer.CompanyLegalFormCode = CompanyLegalFormCode;
                                existingCustomer.CompanyLegalFormCodeText = CompanyLegalFormCodeText;
                                existingCustomer.OrganisationFirstLineName = OrganisationFirstLineName;
                                existingCustomer.OrganisationSecondLineName = OrganisationSecondLineName;
                                existingCustomer.PersonFormOfAddressCode = PersonFormOfAddressCode;
                                existingCustomer.PersonFormOfAddressCodeText = PersonFormOfAddressCodeText;
                                existingCustomer.PersonAcademicTitleCode = PersonAcademicTitleCode;
                                existingCustomer.PersonAcademicTitleCodeText = PersonAcademicTitleCodeText;
                                existingCustomer.PersonGivenName = PersonGivenName;
                                existingCustomer.PersonMiddleName = PersonMiddleName;
                                existingCustomer.PersonFamilyName = PersonFamilyName;
                                existingCustomer.PersonBirthName = PersonBirthName;
                                existingCustomer.PersonNickName = PersonNickName;
                                existingCustomer.PersonGenderCode = PersonGenderCode;
                                existingCustomer.PersonGenderCodeText = PersonGenderCodeText;
                                existingCustomer.PersonBirthDate = PersonBirthDate;
                                existingCustomer.PersonProfessionCode = PersonProfessionCode;
                                existingCustomer.PersonProfessionCodeText = PersonProfessionCodeText;
                                existingCustomer.PersonCommunicationLanguageCode = PersonCommunicationLanguageCode;
                                existingCustomer.PersonCommunicationLanguageCodeText = PersonCommunicationLanguageCodeText;
                                existingCustomer.CreationDateTime = CreationDateTime;
                                existingCustomer.LastchangeDate = ChangeDate;
                                existingCustomer.VerbalCommunicationLanguageCode = VerbalCommunicationLanguageCode;
                                existingCustomer.VerbalCommunicationLanguageCodeText = VerbalCommunicationLanguageCodeText;
                                existingCustomer.BusinessPartnerName = BusinessPartnerName;
                                existingCustomer.ai_ObjectID = ObjectIDAddress;
                                existingCustomer.ai_ParentObjectID = ParentObjectIDAddress;
                                existingCustomer.aiAddressUsage_ObjectID = ObjectIDAddressUsage;
                                existingCustomer.aiAddressUsage_ParentObjectID = ParentObjectIDAddressUsage;
                                existingCustomer.aiAddressUsage_AddressUsageCode = AddressUsageCodeAddressUsage;
                                existingCustomer.aiCustomer_PersonFormOfAddressCodeText = AddressUsageCodeTextAddressUsage;
                                existingCustomer.aiCustomer_ObjectID = ObjectIDCustomer;
                                existingCustomer.aiCustomer_UUID = UUIDCustomer;
                                existingCustomer.aiCustomer_InternalID = InternalIDCustomer;
                                existingCustomer.aiCustomer_CategoryCode = CategoryCodeCustomer;
                                existingCustomer.aiCustomer_CategoryCodeText = CategoryCodeTextCustomer;
                                existingCustomer.aiCustomer_LifeCycleStatusCode = LifeCycleStatusCodeCustomer;
                                existingCustomer.aiCustomer_LifeCycleStatusCodeText = LifeCycleStatusCodeTextCustomer;
                                existingCustomer.aiCustomer_FormattedPartnerNameCustomer = FormattedPartnerNameCustomer;
                                existingCustomer.aiCustomer_SortingFormattedName = SortingFormattedNameCustomer;
                                existingCustomer.aiCustomer_OrganisationFirstLineName = OrganisationFirstLineNameCustomer;
                                existingCustomer.aiCustomer_OrganisationSecondLineName = OrganisationSecondLineNameCustomer;
                                existingCustomer.aiCustomer_CreationDateTime = CreationDateTimeCustomer;
                                existingCustomer.aiCustomer_LastChangeDateTime = LastChangeDateTimeCustomer;
                                existingCustomer.aiCustomer_BusinessPartnerFormattedName = BusinessPartnerNameCustomer;
                                existingCustomer.aiPostalAddress_ObjectID = ObjectIDPostalAddress;
                                existingCustomer.aiPostalAddress_ParentObjectID = ParentObjectIDPostalAddress;
                                existingCustomer.aiPostalAddress_CountryCode = CountryCodePostalAddress;
                                existingCustomer.aiPostalAddress_CountryCodeText = CountryCodeTextPostalAddress;
                                existingCustomer.aiPostalAddress_CareOfName = CareOfNamePostalAddress;
                                existingCustomer.aiPostalAddress_StreetPostalCode = StreetPostalCodePostalAddress;
                                existingCustomer.aiPostalAddress_StreetPrefixName = StreetPrefixNamePostalAddress;
                                existingCustomer.aiPostalAddress_StreetName = StreetNamePostalAddress;
                                existingCustomer.aiPostalAddress_StreetSuffixName = StreetSuffixNamePostalAddress;
                                existingCustomer.aiPostalAddress_AdditionalStreetSuffixName = StreetAdditionalSuffixNamePostalAddress;
                                existingCustomer.aiPostalAddress_HouseID = HouseIDPostalAddress;
                                existingCustomer.aiPostalAddress_CityName = CityNamePostalAddress;
                                existingCustomer.aiPostalAddress_DifferentCityName = DifferentCityNamePostalAddress;
                                existingCustomer.aiPostalAddress_RegionCode = RegionCodePostalAddress;
                                existingCustomer.aiPostalAddress_RegionCodeText = RegionCodeTextPostalAddress;
                                existingCustomer.aiPostalAddress_CountyName = CountyNamePostalAddress;
                                existingCustomer.aiPostalAddress_DistrictName = DistrictNamePostalAddress;
                                existingCustomer.aiPostalAddress_TaxJurisdictionCode = TaxJurisdictionCodePostalAddress;
                                existingCustomer.aiPostalAddress_TaxJurisdictionCodeText = TaxJurisdictionCodeTextPostalAddress;
                                existingCustomer.aiPostalAddress_TimeZoneCode = TimeZoneCodePostalAddress;
                                existingCustomer.aiPostalAddress_TimeZoneCodeText = TimeZoneCodeTextPostalAddress;
                                existingCustomer.aiPostalAddress_CompanyPostalCode = CompanyPostalCodePostalAddress;
                                existingCustomer.aiPostalAddress_POBoxID = POBoxIDPostalAddress;
                                existingCustomer.aiPostalAddress_POBoxPostalCode = POBoxPostalCodePostalAddress;
                                existingCustomer.aiPostalAddress_POBoxDeviatingCountryCode = POBoxDeviatingCountryCodePostalAddress;
                                existingCustomer.aiPostalAddress_POBoxDeviatingCountryCodeText = POBoxDeviatingCountryCodeTextPostalAddress;
                                existingCustomer.aiPostalAddress_POBoxDeviatingRegionCode = POBoxDeviatingRegionCodePostalAddress;
                                existingCustomer.aiPostalAddress_POBoxDeviatingRegionCodeText = POBoxDeviatingRegionCodeTextPostalAddress;
                                existingCustomer.aiPostalAddress_POBoxDeviatingCityName = POBoxDeviatingCityNamePostalAddress;
                                existingCustomer.AS_StreetName = AS_PA_StreetName;
                                existingCustomer.AS_StreetSuffixName = AS_PA_StreetSuffixName;
                                existingCustomer.AS_ADSStreetSuffixName = AS_PA_ADSStreetSuffixName;
                                existingCustomer.AS_PostalCode = AS_PA_PostalCode;
                                existingCustomer.tn_ObjectID = ObjectIDTaxNumber;
                                existingCustomer.tn_ParentObjectID = ParentObjectIDTaxNumber;
                                existingCustomer.tn_CountryCode = CountryCodeTaxNumber;
                                existingCustomer.tn_CountryCodeText = CountryCodeTaxNumber;
                                existingCustomer.tn_TaxNumberTypeCode = TaxNumberTypeCodeTaxNumber;
                                existingCustomer.tn_TaxNumberTypeCodeText = TaxNumberTypeCodeTextTaxNumber;
                                if (TaxNumberIDTaxNumber == "" || TaxNumberIDTaxNumber.Length < 2)
                                {
                                    TaxNumberIDTaxNumber = "00.000.000.0-000.000";
                                }
                                existingCustomer.tn_TaxNumberID = TaxNumberIDTaxNumber;
                                existingCustomer.bd_ObjectID = ObjectIDBankDetail;
                                existingCustomer.bd_ParentObjectID = ParentObjectIDBankDetail;
                                existingCustomer.bd_ID = IDBankDetail;
                                if (BankFormattedNameBankDetail == "" || BankFormattedNameBankDetail == null || BankFormattedNameBankDetail.Length < 2)
                                {
                                    BankFormattedNameBankDetail = "BTPN";
                                }
                                existingCustomer.bd_BankFormattedName = BankFormattedNameBankDetail;
                                if (BankAccountID == "" || BankAccountID == null || BankAccountID.Length < 2)
                                {
                                    BankAccountID = "99999999";
                                }
                                existingCustomer.bd_BankAccountID = BankAccountID;
                                if (BankInternalIDBankDetail == "" || BankInternalIDBankDetail == null || BankInternalIDBankDetail.Length < 2)
                                {
                                    BankInternalIDBankDetail = "1";
                                }
                                existingCustomer.bd_BankInternalID = BankInternalIDBankDetail;
                                existingCustomer.bd_BankAccountIDCheckDigitValue = BankAccountIDCheckDigitValueBankDetail;
                                existingCustomer.bd_BankAccountTypeCode = BankAccountTypeCodeBankDetail;
                                existingCustomer.bd_BankAccountTypeCodeText = BankAccountTypeCodeTextBankDetail;
                                existingCustomer.bd_BankAccountHolderName = BankAccountHolderNameBankDetail;
                                existingCustomer.bd_BankAccountStandardID = BankAccountStandardIDBankDetail;
                                existingCustomer.bd_StartDate = StartDateBankDetail;
                                existingCustomer.bd_EndDate = EndDateBankDetail;
                                existingCustomer.bd_BankDirectoryEntryUUID = BankDirectoryEntryUUIDBankDetail;
                                existingCustomer.bd_BankGroupCode = BankGroupCodeBankDetail;
                                existingCustomer.bd_BankGroupCodeText = BankGroupCodeTextBankDetail;
                                existingCustomer.bd_BankFormattedName = BankFormattedNameBankDetail;
                                existingCustomer.bd_BankStandardID = BankStandardIDBankDetail;
                                existingCustomer.bd_BankCityName = BankCityNameBankDetail;
                                existingCustomer.bd_BankCountryCode = BankCountryCodeBankDetail;
                                existingCustomer.bd_BankCountryCodeText = BankCountryCodeTextBankDetail;
                                existingCustomer.common_ObjectID = ObjectIDCommon;
                                existingCustomer.common_ParentObjectID = ParentObjectIDCommon;
                                existingCustomer.common_VerbalCommunicationLanguageCode = VerbalCommunicationLanguageCodeCommon;
                                existingCustomer.common_VerbalCommunicationLanguageCodeText = VerbalCommunicationLanguageCodeTextCommon;
                                existingCustomer.common_ContactAllowedCode = ContactAllowedCodeCommon;
                                existingCustomer.common_ContactAllowedCodeText = ContactAllowedCodeTextCommon;
                                existingCustomer.common_BusinessPartnerFormattedName = BusinessPartnerFormattedNameCommon;
                                existingCustomer.common_SortingFormattedName = SortingFormattedNameCommon;
                                existingCustomer.common_BusinessPartnerFormattedName = BusinessPartnerFormattedNameCommon;
                                existingCustomer.common_LegalCompetenceIndicator = LegalCompetenceIndicatorCommon;
                                existingCustomer.common_ScriptCode = ScriptCodeCommon;
                                existingCustomer.common_ScriptCodeText = ScriptCodeTextCommon;
                                existingCustomer.common_FormOfAddressCode = FormOfAddressCodeCommon;
                                existingCustomer.common_FormOfAddressCodeText = FormOfAddressCodeTextCommon;
                                existingCustomer.common_NickName = NickNameCommon;
                                existingCustomer.common_NameFormatCountryCode = NameFormatCountryCodeCommon;
                                existingCustomer.common_NameFormatCountryCodeText = NameFormatCountryCodeTextCommon;
                                existingCustomer.common_MiddleName = MiddleNameCommon;
                                existingCustomer.common_GivenName = GivenNameCommon;
                                existingCustomer.common_FamilyName = FamilyNameCommon;
                                existingCustomer.common_BirthName = BirthNameCommon;
                                existingCustomer.common_AcademicTitleCode = AcademicTitleCodeCommon;
                                existingCustomer.common_AcademicTitleCodeText = AcademicTitleCodeTextCommon;
                                existingCustomer.common_BirthDate = BirthDateCommon;
                                existingCustomer.common_GenderCode = GenderCodeCommon;
                                existingCustomer.common_GenderCodeText = GenderCodeTextCommon;
                                existingCustomer.common_CompanyLegalFormCode = CompanyLegalFormCodeCommon;
                                existingCustomer.common_CompanyLegalFormCodeText = CompanyLegalFormCodeTextCommon;
                                existingCustomer.common_SecondLineName = SecondLineNameCommon;
                                existingCustomer.common_FirstLineName = FirstLineNameCommon;
                                existingCustomer.sa_CashDiscountTermsCode = PaymentTermCode;
                                existingCustomer.sa_CashDiscountTermsCodeText = PaymentTermText;
                                existingCustomer.aiConventionalPhone_NormalisedNumberDescription = contactPerson;
                                existingCustomer.aiConventionalPhone_FormattedNumberDescription = FormattedcontactPerson;
                                existingCustomer.aiFacsimile_NormalisedNumberDescription = Facsimile;
                                existingCustomer.aiFacsimile_FormattedNumberDescription = FormattedFacsimile;
                                existingCustomer.aiEmail_NormalisedURI = NormalisedURIEmail;
                                existingCustomer.aiEmail_URI = URI;
                                existingCustomer.processDateTime = DateTime.MinValue;
                                existingCustomer.localLastChange = DateTime.Now;

                                taxcontext.CustMaster.Update(existingCustomer);
                                incNumber++;
                            }
                        }
                        else
                        {
                            customermaster.ObjectID = ObjectID;
                            customermaster.UUID = UUID;
                            customermaster.InternalID = InternalID;
                            customermaster.Bank_Code = "TBMZU";
                            customermaster.CategoryCode = CategoryCode;
                            customermaster.CategoryCodeText = CategoryCodeText;
                            customermaster.LifeCycleStatusCode = LifeCycleStatusCode;
                            customermaster.LifeCycleStatusCodeText = LifeCycleStatusCodeText;
                            customermaster.ABCClassificationCode = ABCClassificationCode;
                            customermaster.ABCClassificationCodeText = ABCClassificationCodeText;
                            customermaster.IndustrialSectorCode = IndustrialSectorCode;
                            customermaster.IndustrialSectorCodeText = IndustrialSectorCodeText;
                            customermaster.NielsenID = NielsenID;
                            customermaster.NielsenIDText = NielsenIDText;
                            customermaster.OrderBlockingReasonCode = OrderBlockingReasonCode;
                            customermaster.OrderBlockingReasonCodeText = OrderBlockingReasonCodeText;
                            customermaster.FulfilmentBlockingReasonCode = FulfilmentBlockingReasonCode;
                            customermaster.FulfilmentBlockingReasonCodeText = FulfilmentBlockingReasonCodeText;
                            customermaster.InvoicingBlockingReasonCode = InvoicingBlockingReasonCode;
                            customermaster.InvoicingBlockingReasonCodeText = InvoicingBlockingReasonCodeText;
                            customermaster.BusinessPartnerFormattedName = BusinessPartnerFormattedName;
                            customermaster.SortingFormattedName = SortingFormattedName;
                            customermaster.ContactAllowedCode = ContactAllowedCode;
                            customermaster.ContactAllowedCodeText = ContactAllowedCodeText;
                            customermaster.LegalCompetenceIndicator = LegalCompetenceIndicator;
                            customermaster.CompanyLegalFormCode = CompanyLegalFormCode;
                            customermaster.CompanyLegalFormCodeText = CompanyLegalFormCodeText;
                            customermaster.OrganisationFirstLineName = OrganisationFirstLineName;
                            customermaster.OrganisationSecondLineName = OrganisationSecondLineName;
                            customermaster.PersonFormOfAddressCode = PersonFormOfAddressCode;
                            customermaster.PersonFormOfAddressCodeText = PersonFormOfAddressCodeText;
                            customermaster.PersonAcademicTitleCode = PersonAcademicTitleCode;
                            customermaster.PersonAcademicTitleCodeText = PersonAcademicTitleCodeText;
                            customermaster.PersonGivenName = PersonGivenName;
                            customermaster.PersonMiddleName = PersonMiddleName;
                            customermaster.PersonFamilyName = PersonFamilyName;
                            customermaster.PersonBirthName = PersonBirthName;
                            customermaster.PersonNickName = PersonNickName;
                            customermaster.PersonGenderCode = PersonGenderCode;
                            customermaster.PersonGenderCodeText = PersonGenderCodeText;
                            customermaster.PersonBirthDate = PersonBirthDate;
                            customermaster.PersonProfessionCode = PersonProfessionCode;
                            customermaster.PersonProfessionCodeText = PersonProfessionCodeText;
                            customermaster.PersonCommunicationLanguageCode = PersonCommunicationLanguageCode;
                            customermaster.PersonCommunicationLanguageCodeText = PersonCommunicationLanguageCodeText;
                            customermaster.CreationDateTime = CreationDateTime;
                            customermaster.LastchangeDate = ChangeDate;
                            customermaster.VerbalCommunicationLanguageCode = VerbalCommunicationLanguageCode;
                            customermaster.VerbalCommunicationLanguageCodeText = VerbalCommunicationLanguageCodeText;
                            customermaster.BusinessPartnerName = BusinessPartnerName;
                            customermaster.ai_ObjectID = ObjectIDAddress;
                            customermaster.ai_ParentObjectID = ParentObjectIDAddress;
                            customermaster.aiAddressUsage_ObjectID = ObjectIDAddressUsage;
                            customermaster.aiAddressUsage_ParentObjectID = ParentObjectIDAddressUsage;
                            customermaster.aiAddressUsage_AddressUsageCode = AddressUsageCodeAddressUsage;
                            customermaster.aiCustomer_PersonFormOfAddressCodeText = AddressUsageCodeTextAddressUsage;
                            customermaster.aiCustomer_ObjectID = ObjectIDCustomer;
                            customermaster.aiCustomer_UUID = UUIDCustomer;
                            customermaster.aiCustomer_InternalID = InternalIDCustomer;
                            customermaster.aiCustomer_CategoryCode = CategoryCodeCustomer;
                            customermaster.aiCustomer_CategoryCodeText = CategoryCodeTextCustomer;
                            customermaster.aiCustomer_LifeCycleStatusCode = LifeCycleStatusCodeCustomer;
                            customermaster.aiCustomer_LifeCycleStatusCodeText = LifeCycleStatusCodeTextCustomer;
                            customermaster.aiCustomer_FormattedPartnerNameCustomer = FormattedPartnerNameCustomer;
                            customermaster.aiCustomer_SortingFormattedName = SortingFormattedNameCustomer;
                            customermaster.aiCustomer_OrganisationFirstLineName = OrganisationFirstLineNameCustomer;
                            customermaster.aiCustomer_OrganisationSecondLineName = OrganisationSecondLineNameCustomer;
                            customermaster.aiCustomer_CreationDateTime = CreationDateTimeCustomer;
                            customermaster.aiCustomer_LastChangeDateTime = LastChangeDateTimeCustomer;
                            customermaster.aiCustomer_BusinessPartnerFormattedName = BusinessPartnerNameCustomer;
                            customermaster.aiPostalAddress_ObjectID = ObjectIDPostalAddress;
                            customermaster.aiPostalAddress_ParentObjectID = ParentObjectIDPostalAddress;
                            customermaster.aiPostalAddress_CountryCode = CountryCodePostalAddress;
                            customermaster.aiPostalAddress_CountryCodeText = CountryCodeTextPostalAddress;
                            customermaster.aiPostalAddress_CareOfName = CareOfNamePostalAddress;
                            customermaster.aiPostalAddress_StreetPostalCode = StreetPostalCodePostalAddress;
                            customermaster.aiPostalAddress_StreetPrefixName = StreetPrefixNamePostalAddress;
                            customermaster.aiPostalAddress_StreetName = StreetNamePostalAddress;
                            customermaster.aiPostalAddress_StreetSuffixName = StreetSuffixNamePostalAddress;
                            customermaster.aiPostalAddress_AdditionalStreetSuffixName = StreetAdditionalSuffixNamePostalAddress;
                            customermaster.aiPostalAddress_HouseID = HouseIDPostalAddress;
                            customermaster.aiPostalAddress_CityName = CityNamePostalAddress;
                            customermaster.aiPostalAddress_DifferentCityName = DifferentCityNamePostalAddress;
                            customermaster.aiPostalAddress_RegionCode = RegionCodePostalAddress;
                            customermaster.aiPostalAddress_RegionCodeText = RegionCodeTextPostalAddress;
                            customermaster.aiPostalAddress_CountyName = CountyNamePostalAddress;
                            customermaster.aiPostalAddress_DistrictName = DistrictNamePostalAddress;
                            customermaster.aiPostalAddress_TaxJurisdictionCode = TaxJurisdictionCodePostalAddress;
                            customermaster.aiPostalAddress_TaxJurisdictionCodeText = TaxJurisdictionCodeTextPostalAddress;
                            customermaster.aiPostalAddress_TimeZoneCode = TimeZoneCodePostalAddress;
                            customermaster.aiPostalAddress_TimeZoneCodeText = TimeZoneCodeTextPostalAddress;
                            customermaster.aiPostalAddress_CompanyPostalCode = CompanyPostalCodePostalAddress;
                            customermaster.aiPostalAddress_POBoxID = POBoxIDPostalAddress;
                            customermaster.aiPostalAddress_POBoxPostalCode = POBoxPostalCodePostalAddress;
                            customermaster.aiPostalAddress_POBoxDeviatingCountryCode = POBoxDeviatingCountryCodePostalAddress;
                            customermaster.aiPostalAddress_POBoxDeviatingCountryCodeText = POBoxDeviatingCountryCodeTextPostalAddress;
                            customermaster.aiPostalAddress_POBoxDeviatingRegionCode = POBoxDeviatingRegionCodePostalAddress;
                            customermaster.aiPostalAddress_POBoxDeviatingRegionCodeText = POBoxDeviatingRegionCodeTextPostalAddress;
                            customermaster.aiPostalAddress_POBoxDeviatingCityName = POBoxDeviatingCityNamePostalAddress;
                            customermaster.AS_StreetName = AS_PA_StreetName;
                            customermaster.AS_StreetSuffixName = AS_PA_StreetSuffixName;
                            customermaster.AS_ADSStreetSuffixName = AS_PA_ADSStreetSuffixName;
                            customermaster.AS_PostalCode = AS_PA_PostalCode;
                            customermaster.tn_ObjectID = ObjectIDTaxNumber;
                            customermaster.tn_ParentObjectID = ParentObjectIDTaxNumber;
                            customermaster.tn_CountryCode = CountryCodeTaxNumber;
                            customermaster.tn_CountryCodeText = CountryCodeTaxNumber;
                            customermaster.tn_TaxNumberTypeCode = TaxNumberTypeCodeTaxNumber;
                            customermaster.tn_TaxNumberTypeCodeText = TaxNumberTypeCodeTextTaxNumber;
                            if (TaxNumberIDTaxNumber == "" || TaxNumberIDTaxNumber.Length < 2)
                            {
                                TaxNumberIDTaxNumber = "00.000.000.0-000.000";
                            }
                            customermaster.tn_TaxNumberID = TaxNumberIDTaxNumber;
                            customermaster.bd_ObjectID = ObjectIDBankDetail;
                            customermaster.bd_ParentObjectID = ParentObjectIDBankDetail;
                            customermaster.bd_ID = IDBankDetail;
                            if (BankFormattedNameBankDetail == "" || BankFormattedNameBankDetail == null || BankFormattedNameBankDetail.Length < 2)
                            {
                                BankFormattedNameBankDetail = "BTPN";
                            }
                            customermaster.bd_BankFormattedName = BankFormattedNameBankDetail;
                            if (BankAccountID == "" || BankAccountID == null || BankAccountID.Length < 2)
                            {
                                BankAccountID = "99999999";
                            }
                            customermaster.bd_BankAccountID = BankAccountID;
                            if (BankInternalIDBankDetail == "" || BankInternalIDBankDetail == null || BankInternalIDBankDetail.Length < 2)
                            {
                                BankInternalIDBankDetail = "1";
                            }
                            customermaster.bd_BankInternalID = BankInternalIDBankDetail;
                            customermaster.bd_BankAccountIDCheckDigitValue = BankAccountIDCheckDigitValueBankDetail;
                            customermaster.bd_BankAccountTypeCode = BankAccountTypeCodeBankDetail;
                            customermaster.bd_BankAccountTypeCodeText = BankAccountTypeCodeTextBankDetail;
                            customermaster.bd_BankAccountHolderName = BankAccountHolderNameBankDetail;
                            customermaster.bd_BankAccountStandardID = BankAccountStandardIDBankDetail;
                            customermaster.bd_StartDate = StartDateBankDetail;
                            customermaster.bd_EndDate = EndDateBankDetail;
                            customermaster.bd_BankDirectoryEntryUUID = BankDirectoryEntryUUIDBankDetail;
                            customermaster.bd_BankGroupCode = BankGroupCodeBankDetail;
                            customermaster.bd_BankGroupCodeText = BankGroupCodeTextBankDetail;
                            customermaster.bd_BankFormattedName = BankFormattedNameBankDetail;
                            customermaster.bd_BankStandardID = BankStandardIDBankDetail;
                            customermaster.bd_BankCityName = BankCityNameBankDetail;
                            customermaster.bd_BankCountryCode = BankCountryCodeBankDetail;
                            customermaster.bd_BankCountryCodeText = BankCountryCodeTextBankDetail;
                            customermaster.common_ObjectID = ObjectIDCommon;
                            customermaster.common_ParentObjectID = ParentObjectIDCommon;
                            customermaster.common_VerbalCommunicationLanguageCode = VerbalCommunicationLanguageCodeCommon;
                            customermaster.common_VerbalCommunicationLanguageCodeText = VerbalCommunicationLanguageCodeTextCommon;
                            customermaster.common_ContactAllowedCode = ContactAllowedCodeCommon;
                            customermaster.common_ContactAllowedCodeText = ContactAllowedCodeTextCommon;
                            customermaster.common_BusinessPartnerFormattedName = BusinessPartnerFormattedNameCommon;
                            customermaster.common_SortingFormattedName = SortingFormattedNameCommon;
                            customermaster.common_BusinessPartnerFormattedName = BusinessPartnerFormattedNameCommon;
                            customermaster.common_LegalCompetenceIndicator = LegalCompetenceIndicatorCommon;
                            customermaster.common_ScriptCode = ScriptCodeCommon;
                            customermaster.common_ScriptCodeText = ScriptCodeTextCommon;
                            customermaster.common_FormOfAddressCode = FormOfAddressCodeCommon;
                            customermaster.common_FormOfAddressCodeText = FormOfAddressCodeTextCommon;
                            customermaster.common_NickName = NickNameCommon;
                            customermaster.common_NameFormatCountryCode = NameFormatCountryCodeCommon;
                            customermaster.common_NameFormatCountryCodeText = NameFormatCountryCodeTextCommon;
                            customermaster.common_MiddleName = MiddleNameCommon;
                            customermaster.common_GivenName = GivenNameCommon;
                            customermaster.common_FamilyName = FamilyNameCommon;
                            customermaster.common_BirthName = BirthNameCommon;
                            customermaster.common_AcademicTitleCode = AcademicTitleCodeCommon;
                            customermaster.common_AcademicTitleCodeText = AcademicTitleCodeTextCommon;
                            customermaster.common_BirthDate = BirthDateCommon;
                            customermaster.common_GenderCode = GenderCodeCommon;
                            customermaster.common_GenderCodeText = GenderCodeTextCommon;
                            customermaster.common_CompanyLegalFormCode = CompanyLegalFormCodeCommon;
                            customermaster.common_CompanyLegalFormCodeText = CompanyLegalFormCodeTextCommon;
                            customermaster.common_SecondLineName = SecondLineNameCommon;
                            customermaster.common_FirstLineName = FirstLineNameCommon;
                            customermaster.sa_CashDiscountTermsCode = PaymentTermCode;
                            customermaster.sa_CashDiscountTermsCodeText = PaymentTermText;
                            customermaster.aiConventionalPhone_NormalisedNumberDescription = contactPerson;
                            customermaster.aiConventionalPhone_FormattedNumberDescription = FormattedcontactPerson;
                            customermaster.aiFacsimile_NormalisedNumberDescription = Facsimile;
                            customermaster.aiFacsimile_FormattedNumberDescription = FormattedFacsimile;
                            customermaster.aiEmail_NormalisedURI = NormalisedURIEmail;
                            customermaster.aiEmail_URI = URI;
                            customermaster.processDateTime = DateTime.MinValue;
                            customermaster.localLastChange = DateTime.Now;


                            taxcontext.CustMaster.Add(customermaster);
                            incNumber++;
                        }
                    }
                    skip += top;
                }

                taxcontext.SaveChanges();

                cntData = incNumber != 0 ? $"{incNumber} customer(s) updated." : "No new data to update.";
                if (incNumber > 0) {
                    Task<int> processTask = DataProcessing.processCustMaster_V2(taxcontext, overwriteAll);
                    processTask.Wait();

                }

            }

            return cntData;
        }

        public string UpdateCustomerInvoice(DateOnly tanggalDariString, DateOnly tanggalSampaiString)
        {
            int incNumber = 0;
            //int n = 0;
            string cntData = "";

            Parameters param = new Parameters();
            Utils utils = new Utils();

            using (var client = new HttpClient())
            {
                var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                int top = 100; // Number of records to retrieve in each request
                int skip = 0; // Number of records to skip

                bool moreRecords = true;
                DateTime date = DateTime.MinValue;
                DateTime CurrentDate = DateTime.Now;


                List<CustInvoice> db = new List<CustInvoice>();

                while (moreRecords)
                {
                    string filter = String.Format("&$expand=PaymentControl,BuyerParty,BuyerParty/BuyerPartyName,BuyerParty/BuyerPartyFormattedAddress,BusinessTransactionDocumentReference," +
                        "InvolvedParty,InvolvedParty/InvolvedPartyDisplayName,InvolvedParty/InvolvedPartyFormattedAddress,CashDiscountTerms,PriceAndTaxCalculation,Item,Item/ItemPriceAndTaxCalculation,Item/ItemPriceAndTaxCalculation/ItemMainPrice,Item/ItemBusinessTransactionDocumentReference," +
                        "Item/ItemOriginCustomerInvoiceItemReference,Item/ItemParty,Item/SalesUnitItemParty,Item/ItemText,BillFromParty,BillToParty,OriginCustomerInvoiceReference,TaxReportingUnitParty,TextContent,Item/ItemPriceAndTaxCalculation/ItemTaxDetail" +
                        "&$filter=Date ge datetime'{2}' and Date le datetime'{3}'&$top={0}&$skip={1}",
                        top, skip, tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"), tanggalSampaiString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                    string uriTarget = param.uriAPI["CustomerInvoiceNew"] + filter;

                    Task<HttpResponseMessage> responseTask = client.GetAsync(uriTarget);
                    responseTask.Wait();






                    var result = responseTask.Result;

                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    var message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

                    if (jsonEnumerableData.Count == 0)
                    {
                        moreRecords = false;
                        continue;
                    }

                    foreach (JObject data in jsonEnumerableData)
                    {
                        CustInvoice customerinvoice = new CustInvoice();
                        string? ReleaseStatusCode = data.Value<JToken>("ReleaseStatusCode")?.ToString();
                        string? ReleaseStatusCodeText = data.Value<JToken>("ReleaseStatusCodeText")?.ToString();
                        string? CancellationDocumentIndicator = data.Value<JToken>("CancellationDocumentIndicator")?.ToString();
                        List<Dictionary<string, object>>[] itemArray = new List<Dictionary<string, object>>[50000];
                        string? ProcessingTypeCodeText = data.Value<JToken>("ProcessingTypeCodeText").ToString();
                        if (!(ProcessingTypeCodeText.Equals("Invoice")) || !(ReleaseStatusCode.Equals("3")) || !(ReleaseStatusCode.Equals("4")) || !(ReleaseStatusCode.Equals("5")) || !(CancellationDocumentIndicator.Equals("False")))
                            continue;
                        string? ObjectID = data.Value<JToken>("ObjectID")?.ToString();
                        DateTime Date = data.Value<DateTime>("Date");
                        string? ID = data.Value<JToken>("ID")?.ToString();
                        string? ReferenceBusinessTransactionDocumentID = data.Value<JToken>("ReferenceBusinessTransactionDocumentID")?.ToString();
                        string? ProcessingTypeCode = data.Value<JToken>("ProcessingTypeCode")?.ToString();
                        string? TypeCode = data.Value<JToken>("TypeCode")?.ToString();
                        string? TypeCodeText = data.Value<JToken>("TypeCodeText")?.ToString();

                        DateTime? DeviatingPostingDate = data.Value<DateTime?>("DeviatingPostingDate") ?? DateTime.MinValue;
                        DateTime? CreationDateTime = data.Value<DateTime?>("CreationDateTime");
                        string? ConsistencyStatusCode = data.Value<JToken>("ConsistencyStatusCode")?.ToString();
                        string? ConsistencyStatusCodeText = data.Value<JToken>("ConsistencyStatusCodeText")?.ToString();

                        string? ApprovalStatusCode = data.Value<JToken>("ApprovalStatusCode")?.ToString();
                        string? ApprovalStatusCodeText = data.Value<JToken>("ApprovalStatusCodeText")?.ToString();
                        decimal? TotalGrossAmount = (decimal?)(data.Value<JToken>("TotalGrossAmount") ?? 0);
                        string? TotalGrossAmountCurrencyCode = data.Value<JToken>("TotalGrossAmountCurrencyCode")?.ToString();
                        string? TotalGrossAmountCurrencyCodeText = data.Value<JToken>("TotalGrossAmountCurrencyCodeText")?.ToString();
                        decimal? TotalNetAmount = (decimal?)(data.Value<JToken>("TotalNetAmount") ?? 0);
                        string? TotalNetAmountCurrencyCode = data.Value<JToken>("TotalNetAmountCurrencyCode")?.ToString();
                        string? TotalNetAmountCurrencyCodeText = data.Value<JToken>("TotalNetAmountCurrencyCodeText")?.ToString();
                        decimal? TotalTaxAmount = (decimal?)(data.Value<JToken>("TotalTaxAmount") ?? 0);
                        string? TotalTaxAmountCurrencyCode = data.Value<JToken>("TotalTaxAmountCurrencyCode")?.ToString();
                        string? TotalTaxAmountCurrencyCodeText = data.Value<JToken>("TotalTaxAmountCurrencyCodeText")?.ToString();
                        string? TextExistsIndicator = data.Value<JToken>("TextExistsIndicator")?.ToString();
                        string? UUID = data.Value<JToken>("UUID")?.ToString();
                        string? LegalID = data.Value<JToken>("LegalID")?.ToString();
                        string? AccountsReceivableDueItemTypeCode = data.Value<JToken>("AccountsReceivableDueItemTypeCode")?.ToString();
                        string? AccountsReceivableDueItemTypeCodeText = data.Value<JToken>("AccountsReceivableDueItemTypeCodeText")?.ToString();
                        DateTime? LastChangeDateTime = data.Value<DateTime?>("LastChangeDateTime") ?? DateTime.MinValue;
                        string? TransferLocationName = data.Value<JToken>("TransferLocationName")?.ToString();
                        string? ClassificationCode = data.Value<JToken>("ClassificationCode")?.ToString();
                        string? ClassificationCodeText = data.Value<JToken>("ClassificationCodeText")?.ToString();
                        string? CurrencyCode = data.Value<JToken>("CurrencyCode")?.ToString();
                        string? CurrencyCodeText = data.Value<JToken>("CurrencyCodeText")?.ToString();

                        DateTime? ChangeDate = data.Value<DateTime?>("LastChangeDateTime");
                        //Get Day,Month,Year
                        int? LastModifiedDate = data.Value<DateTime?>("LastChangeDateTime")?.Day;
                        int? LastModifiedMonth = data.Value<DateTime?>("LastChangeDateTime")?.Month;
                        int? LastModifiedYear = data.Value<DateTime?>("LastChangeDateTime")?.Year;

                        //Payment Control
                        JToken PC = data.Value<JToken>("PaymentControl");
                        string? ObjectID_PaymentControl = PC.Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? ParentObjectID_PaymentControl = PC.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                        string? PaymentReferenceID_PaymentControl = PC.Value<JToken>("PaymentReferenceID")?.ToString() ?? " ";
                        string? PaymentReferenceTypeCode_PaymentControl = PC.Value<JToken>("PaymentReferenceID")?.ToString() ?? " ";
                        string? PaymentReferenceTypeCodeText_PaymentControl = PC.Value<JToken>("PaymentReferenceTypeCodeText")?.ToString() ?? " ";
                        string? PaymentFormCode_PaymentControl = PC.Value<JToken>("PaymentFormCode")?.ToString() ?? " ";
                        string? PaymentFormCodeText_PaymentControl = PC.Value<JToken>("PaymentFormCodeText")?.ToString() ?? " ";

                        //Buyer Party
                        JToken BP = data.Value<JToken>("BuyerParty");
                        string? ObjectID_BuyerParty = BP.Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? ParentObjectID_BuyerParty = BP.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                        string? PartyID_BuyerParty = BP.Value<JToken>("PartyID")?.ToString() ?? " ";
                        JToken BPName = BP.Value<JToken>("BuyerPartyName");
                        string? ObjectID_BPName = BPName.FirstOrDefault().Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? FormattedName_BPName = BPName.FirstOrDefault().Value<JToken>("FormattedName")?.ToString() ?? " ";
                        JToken BPFormatAddress = BP.Value<JToken>("BuyerPartyFormattedAddress");
                        string? ObjectID_BPFormattedAddress = BPFormatAddress.FirstOrDefault().Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? FormattedPostalAddressDescription_BPFormattedAddress = BPFormatAddress.FirstOrDefault().Value<JToken>("FormattedPostalAddressDescription")?.ToString() ?? " ";

                        //Involved Party
                        JToken IP = data.Value<JToken>("InvolvedParty");
                        string[] ObjectID_IP = new string[5];
                        string[] ParentObjectID_IP = new string[5];
                        string[] PartyID_IP = new string[5];
                        string[] PartyTypeCode_IP = new string[5];
                        string[] PartyTypeCodeText_IP = new string[5];
                        string[] RoleCode_IP = new string[5];
                        string[] RoleCodeText_IP = new string[5];
                        string[] ObjectID_IPName = new string[5];
                        string[] FormattedName_IPName = new string[5];
                        string[] ObjectID_IPAddress = new string[5];
                        string[] FormattedPostalAddressDescription_IPAddress = new string[5];
                        int i = 0;
                        foreach (JObject data2 in IP)
                        {
                            ObjectID_IP[i] = data2.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            ParentObjectID_IP[i] = data2.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            PartyID_IP[i] = data2.Value<JToken>("PartyID")?.ToString() ?? " ";
                            PartyTypeCode_IP[i] = data2.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                            PartyTypeCodeText_IP[i] = data2.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";
                            RoleCode_IP[i] = data2.Value<JToken>("RoleCode")?.ToString() ?? " ";
                            RoleCodeText_IP[i] = data2.Value<JToken>("RoleCodeText")?.ToString() ?? " ";
                            JToken IPName = data2.Value<JToken>("InvolvedPartyDisplayName");
                            ObjectID_IPAddress[i] = IPName?.First().Value<JToken>("ObjectID").ToString() ?? " ";
                            FormattedName_IPName[i] = IPName?.First().Value<JToken>("FormattedName").ToString() ?? " ";
                            JToken IPFormattedAddress = data2.Value<JToken>("InvolvedPartyFormattedAddress");
                            ObjectID_IPAddress[i] = IPFormattedAddress?.First().Value<JToken>("ObjectID")?.ToString() ?? " ";
                            FormattedPostalAddressDescription_IPAddress[i] = IPFormattedAddress?.First().Value<JToken>("FormattedPostalAddressDescription")?.ToString() ?? " ";
                            i += 1;
                        }

                        //Cash Discount Term
                        JToken CDT = data.Value<JToken>("CashDiscountTerms");
                        string? ObjectID_CDT = " ";
                        string? ParentObjectID_CDT = " ";
                        string? PaymentTermsCode_CDT = " ";
                        string? PaymentTermsCodeText_CDT = "Immediately";
                        DateTime? FullPaymentEndDate_CDT = DateTime.MinValue;
                        DateTime? PaymentBaselineDate_CDT = DateTime.MinValue;
                        if (CDT.Count() > 1)
                        {
                            ObjectID_CDT = CDT.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            ParentObjectID_CDT = CDT.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            PaymentTermsCode_CDT = CDT.Value<JToken>("PaymentTermsCode")?.ToString() ?? " ";
                            PaymentTermsCodeText_CDT = CDT.Value<JToken>("PaymentTermsCodeText")?.ToString() ?? "Immediately";
                            if (PaymentTermsCodeText_CDT.Length == 0)
                            {
                                PaymentTermsCodeText_CDT = "Immediately";
                            }
                            FullPaymentEndDate_CDT = CDT.Value<DateTime?>("FullPaymentEndDate") ?? DateTime.MinValue;
                            PaymentBaselineDate_CDT = CDT.Value<DateTime?>("PaymentBaselineDate") ?? DateTime.MinValue;
                        }

                        //Price and Tax Calculation
                        JToken PATC = data.Value<JToken>("PriceAndTaxCalculation");
                        string? ObjectID_PATC = " ";
                        string? ParentObjectID_PATC = " ";
                        string? CurrencyCode_PATC = " ";
                        string? CurrencyCodeText_PATC = " ";
                        string? PricingProcedureCode_PATC = " ";
                        string? PricingProcedureCodeText_PATC = " ";
                        if (PATC.Count() > 1)
                        {
                            ObjectID_PATC = PATC.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            ParentObjectID_PATC = PATC.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            CurrencyCode_PATC = PATC.Value<JToken>("CurrencyCode")?.ToString() ?? " ";
                            CurrencyCodeText_PATC = PATC.Value<JToken>("CurrencyCodeText")?.ToString() ?? " ";
                            PricingProcedureCode_PATC = PATC.Value<JToken>("PricingProcedureCode")?.ToString() ?? " ";
                            PricingProcedureCodeText_PATC = PATC.Value<JToken>("PricingProcedureCodeText")?.ToString() ?? " ";
                        }


                        int n = 0;

                        JToken Item = data.Value<JToken>("Item");
                        foreach (JObject data3 in Item)
                        {
                            List<Dictionary<string, object>> itemsData = new List<Dictionary<string, object>>();

                            JToken meta = data3.Value<JToken>("__metadata");

                            var itemData = new Dictionary<string, object>
                            {
                                { "Type", meta.Value<JToken>("type")?.ToString() ?? " " },
                                { "ObjectID_Item", data3.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                { "ParentObjectID_Item", data3.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                { "ID_Item", data3.Value<JToken>("ID")?.ToString() ?? " " },
                                { "InvID_Item", data.Value<JToken>("ID")?.ToString() ?? " "},
                                { "ProcessingTypeCode_Item", data3.Value<JToken>("ProcessingTypeCode")?.ToString() ?? " " },
                                { "ProcessingTypeCodeText_Item", data3.Value<JToken>("ProcessingTypeCodeText")?.ToString() ?? " " },
                                { "ProductID_Item", data3.Value<JToken>("ProductID")?.ToString() ?? " " },
                                { "ProductTypeCode_Item", data3.Value<JToken>("ProductTypeCode")?.ToString() ?? " " },
                                { "ProductTypeCodeText_Item", data3.Value<JToken>("ProductTypeCodeText")?.ToString() ?? " " },
                                { "CashDiscountDeductibleIndicator_Item", data3.Value<JToken>("CashDiscountDeductibleIndicator")?.ToString() ?? " " },
                                { "Description_Item", data3.Value<JToken>("Description")?.ToString() ?? " " },
                                { "Quantity_Item", (decimal?)(data3.Value<JToken>("Quantity") ?? 0) },
                                { "QuantityUnitCode_Item", data3.Value<JToken>("QuantityUnitCode")?.ToString() ?? " " },
                                { "QuantityUnitCodeText_Item", data3.Value<JToken>("QuantityUnitCodeText")?.ToString() ?? " " },
                                { "GrossAmount_Item", (decimal?)(data3.Value<JToken>("GrossAmount") ?? 0) },
                                { "GrossAmountCurrencyCode_Item", data3.Value<JToken>("GrossAmountCurrencyCode")?.ToString() ?? " " },
                                { "GrossAmountCurrencyCodeText_Item", data3.Value<JToken>("GrossAmountCurrencyCodeText")?.ToString() ?? " " },
                                { "NetAmount_Item", (decimal?)(data3.Value<JToken>("NetAmount") ?? 0) },
                                { "NetAmountCurrencyCode_Item", data3.Value<JToken>("NetAmountCurrencyCode")?.ToString() ?? " " },
                                { "NetAmountCurrencyCodeText_Item", data3.Value<JToken>("NetAmountCurrencyCodeText")?.ToString() ?? " " },
                                { "TaxAmount_Item", (decimal?)(data3.Value<JToken>("TaxAmount") ?? 0) },
                                { "TaxAmountCurrencyCode_Item", data3.Value<JToken>("TaxAmountCurrencyCode")?.ToString() ?? " " },
                                { "TaxAmountCurrencyCodeText_Item", data3.Value<JToken>("TaxAmountCurrencyCodeText")?.ToString() ?? " " },
                                { "ProvisionStartDate_Item", data3.Value<DateTime?>("ProvisionStartDate") ?? DateTime.MinValue },
                                { "ProvisionDate_Item", data3.Value<DateTime?>("ProvisionDate") ?? DateTime.MinValue },
                                { "SalesOrganisationID_Item", data3.Value<JToken>("SalesOrganisationID")?.ToString() ?? " " },
                                { "DistributionChannelCode_Item", data3.Value<JToken>("DistributionChannelCode")?.ToString() ?? " " },
                                { "DistributionChannelCodeText_Item", data3.Value<JToken>("DistributionChannelCodeText")?.ToString() ?? " " },
                                { "SalesOrganisationUUID_Item", data3.Value<JToken>("SalesOrganisationUUID")?.ToString() ?? " " },
                                { "PartyID_Item", data3.Value<JToken>("PartyID")?.ToString() ?? " " },
                                { "PartyUUID_Item", data3.Value<JToken>("PartyUUID")?.ToString() ?? " " },
                                { "RoleCategoryCode_Item", data3.Value<JToken>("RoleCategoryCode")?.ToString() ?? " " },
                                { "RoleCategoryCodeText_Item", data3.Value<JToken>("RoleCategoryCodeText")?.ToString() ?? " " },
                                { "RoleCode_Item", data3.Value<JToken>("RoleCode")?.ToString() ?? " " },
                                { "RoleCodeText_Item", data3.Value<JToken>("RoleCodeText")?.ToString() ?? " " },
                                { "PartyID1_Item", data3.Value<JToken>("PartyID1")?.ToString() ?? " " },
                                { "PartyUUID1_Item", data3.Value<JToken>("PartyUUID1")?.ToString() ?? " " },
                                { "RoleCategoryCode1Text_Item", data3.Value<JToken>("RoleCategoryCode1Text")?.ToString() ?? " " },
                                { "RoleCode1_Item", data3.Value<JToken>("RoleCode1")?.ToString() ?? " " },
                                { "RoleCode1Text_Item", data3.Value<JToken>("RoleCode1Text")?.ToString() ?? " " }
                            };
                            itemsData.Add(itemData);

                            JToken IPTC = data3.Value<JToken>("ItemPriceAndTaxCalculation");
                            JToken IPTC_Meta = IPTC.Value<JToken>("__metadata");
                            var itemData2 = new Dictionary<string, object>
                            {
                                { "Type", IPTC_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                { "ObjectID_Item", IPTC.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                { "ParentObjectID_Item", IPTC.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                { "CountryCode_Item", IPTC.Value<JToken>("CountryCode")?.ToString() ?? " " },
                                { "CountryCodeText_Item", IPTC.Value<JToken>("CountryCodeText")?.ToString() ?? " " },
                                { "TaxJurisdictionCode_Item", IPTC.Value<JToken>("TaxJurisdictionCode")?.ToString() ?? " " },
                                { "TaxJurisdictionCodeText_Item", IPTC.Value<JToken>("TaxJurisdictionCodeText")?.ToString() ?? " " },
                                { "RegisterDateTime_Item", IPTC.Value<DateTime?>("RegisterDateTime") ?? DateTime.MinValue },
                                { "TaxationCharacteristicsCode_Item", IPTC.Value<JToken>("TaxationCharacteristicsCode")?.ToString() ?? " " },
                                { "TaxationCharacteristicsCodeText_Item", IPTC.Value<JToken>("TaxationCharacteristicsCodeText")?.ToString() ?? " " },
                                { "WithholdingTaxationCharacteristicsCode_Item", IPTC.Value<JToken>("WithholdingTaxationCharacteristicsCode")?.ToString() ?? " " },
                                { "WithholdingTaxationCharacteristicsCodeText_Item", IPTC.Value<JToken>("WithholdingTaxationCharacteristicsCodeText")?.ToString() ?? " " },
                            };
                            itemsData.Add(itemData2);

                            JToken TD = IPTC.Value<JToken>("ItemTaxDetail");
                            JToken TD_Meta = TD.First().Value<JToken>("__metadata");
                            var itemDataTax = new Dictionary<string, object>
                            {
                                { "Type",TD_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                { "ObjectID", TD.FirstOrDefault().Value<JToken>("ObjectID")?.ToString() ?? " " },
                                { "ParentObjectID", TD.FirstOrDefault().Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                { "TypeCode", TD.FirstOrDefault().Value<JToken>("TypeCode")?.ToString() ?? " " },
                                { "TypeCodeText", TD.FirstOrDefault().Value<JToken>("TypeCodeText")?.ToString() ?? " " },
                                { "RateTypeCode", TD.FirstOrDefault().Value<JToken>("RateTypeCode")?.ToString() ?? " " },
                                { "RateTypeCodeText", TD.FirstOrDefault().Value<JToken>("RateTypeCodeText")?.ToString() ?? " " }
                            };
                            itemsData.Add(itemDataTax);

                            JToken Reference = data3.Value<JToken>("ItemBusinessTransactionDocumentReference");
                            string OutBoundDelivID = " ";
                            string SalesOrderID = " ";
                            string error = "";
                            foreach (JObject data4 in Reference)
                            {
                                string typecode = data4.Value<JToken>("TypeCode")?.ToString();
                                //Get ID for Purchase Order ID
                                // if (typecode != "001")
                                // continue;

                                foreach (JObject data5 in Reference)
                                {
                                    if (data5.Value<JToken>("TypeCode")?.ToString() == "73") {
                                        OutBoundDelivID = data5.Value<JToken>("ID")?.ToString() ?? "Empty";
                                    }
                                    if (data5.Value<JToken>("TypeCode")?.ToString() == "114")
                                    {
                                        SalesOrderID = data5.Value<JToken>("ID")?.ToString() ?? "Empty";
                                    }
                                }

                                JToken Reference_Meta = data4.Value<JToken>("__metadata");
                                var itemData3 = new Dictionary<string, object>
                                {
                                    { "Type", Reference_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                    { "ObjectID", data4.Value<JToken>("ObjectUD")?.ToString() ?? " " },
                                    { "ParentObjectID", data4.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                    { "RelationshipRoleCode", data4.Value<JToken>("RelationshipRoleCode")?.ToString() ?? " " },
                                    { "RelationshipRoleCodeText", data4.Value<JToken>("RelationshipRoleCodeText")?.ToString() ?? " " },
                                    { "ID", data4.Value<JToken>("ID")?.ToString() ?? " " },
                                    { "OutboundDeliveryID", OutBoundDelivID},
                                    { "SalesOrderID", SalesOrderID },
                                    { "ItemID", data4.Value<JToken>("ItemID")?.ToString() ?? " " },
                                    { "ItemTypeCode", data4.Value<JToken>("ItemTypeCode")?.ToString() ?? " " },
                                    { "ItemTypeCodeText", data4.Value<JToken>("ItemTypeCodeText")?.ToString() ?? " " },
                                    { "TypeCode", data4.Value<JToken>("TypeCode")?.ToString() ?? " " },
                                    { "TypeCodeText", data4.Value<JToken>("TypeCodeText")?.ToString() ?? " " },
                                };
                                if (itemData3 == null)
                                {
                                    error = "HIT";
                                }
                                itemsData.Add(itemData3);
                            }

                            JToken MP = IPTC.Value<JToken>("ItemMainPrice");
                            JToken MP_Meta = MP.Value<JToken>("__metadata");
                            var itemData4 = new Dictionary<string, object>
                            {
                                { "Type", MP_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                { "ObjectID", MP.Value<JToken>("ObjectUD")?.ToString() ?? " " },
                                { "ParentObjectID", MP.Value<JToken>("ParentObjectUD")?.ToString() ?? " " },
                                { "CalculatedAmount", (decimal?)(MP.Value<JToken>("CalculatedAmount") ?? 0 )},
                                { "CurrencyCode", MP.Value<JToken>("CurrencyCode")?.ToString() ?? " " },
                                { "CurrencyCodeText", MP.Value<JToken>("CurrencyCodeText")?.ToString() ?? " " },
                                { "Amount", (decimal?)(MP.Value<JToken>("Amount") ?? 0 )},
                                { "CurrencyCode1", MP.Value<JToken>("CurrencyCode1")?.ToString() ?? " " },
                                { "CurrencyCodeText1", MP.Value<JToken>("CurrencyCodeText1")?.ToString() ?? " " },
                                { "Quantity", (decimal?)(MP.Value<JToken>("Quantity") ?? 0 )},
                                { "unitCode", MP.Value<JToken>("unitCode")?.ToString() ?? " " },
                                { "unitCodeText", MP.Value<JToken>("unitCodeText")?.ToString() ?? " " },
                                { "Description", MP.Value<JToken>("Description")?.ToString() ?? " " },
                                { "EffectiveIndicator", MP.Value<JToken>("EffectiveIndicator")?.ToString() ?? " " },
                                { "InactivityReasonCode", MP.Value<JToken>("InactivityReasonCode")?.ToString() ?? " " },
                                { "InactivityReasonCodeText", MP.Value<JToken>("InactivityReasonCodeText")?.ToString() ?? " " },
                                { "ManuallyChangedIndicator", MP.Value<JToken>("ManuallyChangedIndicator")?.ToString() ?? " " },
                                { "BaseDecimalValue", (decimal?)(MP.Value<JToken>("BaseDecimalValue") ?? 0 )},
                                { "BaseMeasureUnitCode", MP.Value<JToken>("BaseMeasureUnitCode")?.ToString() ?? " " },
                                { "BaseMeasureUnitCodeText", MP.Value<JToken>("BaseMeasureUnitCodeText")?.ToString() ?? " " },
                                { "DecimalValue", (decimal?)(MP.Value<JToken>("DecimalValue") ?? 0 )},
                                { "TypeCode", MP.Value<JToken>("TypeCode")?.ToString() ?? " " },
                                { "TypeCodeText", MP.Value<JToken>("TypeCodeText")?.ToString() ?? " " }
                            };

                            itemsData.Add(itemData4);

                            JToken IText = data3.Value<JToken>("ItemText");
                            if (IText.Count() > 0)
                            {
                                foreach (JObject itext in IText)
                                {
                                    string? ItemText_TypeCode = itext.Value<JToken>("TypeCode")?.ToString() ?? " ";
                                    //if (ItemText_TypeCode != "10024" && ItemText_TypeCode != "10058")
                                    if (ItemText_TypeCode != "10024")
                                        continue;
                                    JToken IText_Meta = itext.Value<JToken>("__metadata");
                                    var itemData5 = new Dictionary<string, object>
                                    {
                                        { "Type", IText_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                        { "ObjectID", itext.Value<JToken>("ObjectID")?.ToString() ?? " "},
                                        { "ParentObjectID", itext.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                        { "Text", itext.Value<JToken>("Text")?.ToString() ?? " " },
                                        { "LanguageCode", itext.Value<JToken>("LanguageCode")?.ToString() ?? " " },
                                        { "LanguageCodeText", itext.Value<JToken>("LanguageCodeText")?.ToString() ?? " " },
                                        { "TypeCode", itext.Value<JToken>("TypeCode")?.ToString() ?? " " },
                                        { "TypeCodeText", itext.Value<JToken>("TypeCodeText")?.ToString() ?? " " },
                                        { "AuthorUUID", itext.Value<JToken>("AuthorUUID")?.ToString() ?? " " },
                                        { "AuthorName", itext.Value<JToken>("AuthorName")?.ToString() ?? " " },
                                        { "CreatedOn", (DateTime?)itext.Value<DateTime?>("CreatedOn") ?? DateTime.MinValue },
                                        { "CreatedBy", itext.Value<JToken>("CreatedBy")?.ToString() ?? " " },
                                        { "UpdatedOn", (DateTime?)itext.Value<DateTime?>("UpdatedOn") ?? DateTime.MinValue },
                                        { "LastUpdatedBy", itext.Value<JToken>("LastUpdatedBy")?.ToString() ?? " " },
                                        { "FormattedText", itext.Value<JToken>("FormattedText")?.ToString() ?? " " }
                                    };
                                    itemsData.Add(itemData5);
                                }
                            }

                            itemArray[n] = itemsData;
                            n++;
                        }
                        Dictionary<string, object>? secondItemData = null;
                        Dictionary<string, object>? thirdItemData = null;
                        Dictionary<string, object>? fourthItemData = null;

                        //Bill From Party
                        JToken BFP = data.Value<JToken>("BillFromParty");
                        string? ObjectID_BFP = BFP.Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? ParentObjectID_BFP = BFP.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                        string? PartyTypeCode_BFP = BFP.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                        string? PartyTypeCodeText_BFP = BFP.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";
                        string? PartyID_BFP = BFP.Value<JToken>("PartyID")?.ToString() ?? " ";
                        string? PartyUUID_BFP = BFP.Value<JToken>("PartyUUID")?.ToString() ?? " ";
                        string? RoleCategoryCode_BFP = BFP.Value<JToken>("RoleCategoryCode")?.ToString() ?? " ";
                        string? RoleCategoryCodeText_BFP = BFP.Value<JToken>("RoleCategoryCodeText")?.ToString() ?? " ";
                        string? RoleCode_BFP = BFP.Value<JToken>("RoleCode")?.ToString() ?? " ";
                        string? RoleCodeText_BFP = BFP.Value<JToken>("RoleCodeText")?.ToString() ?? " ";
                        string? AddressHostTypeCode_BFP = BFP.Value<JToken>("AddressHostTypeCode")?.ToString() ?? " ";
                        string? AddressHostTypeCodeText_BFP = BFP.Value<JToken>("AddressHostTypeCodeText")?.ToString() ?? " ";
                        string? AddressHostUUID_BFP = BFP.Value<JToken>("AddressHostUUID")?.ToString() ?? " ";

                        //Bill To Party
                        JToken BTP = data.Value<JToken>("BillToParty");
                        string? ObjectID_BTP = BTP.Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? ParentObjectID_BTP = BTP.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                        string? PartyUUID_BTP = BTP.Value<JToken>("PartyUUID")?.ToString() ?? " ";
                        string? RoleCategoryCode_BTP = BTP.Value<JToken>("RoleCategoryCode")?.ToString() ?? " ";
                        string? RoleCategoryCodeText_BTP = BTP.Value<JToken>("RoleCategoryCodeText")?.ToString() ?? " ";
                        string? RoleCode_BTP = BTP.Value<JToken>("RoleCode")?.ToString() ?? " ";
                        string? RoleCodeText_BTP = BTP.Value<JToken>("RoleCodeText")?.ToString() ?? " ";
                        string? PartyTypeCode_BTP = BTP.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                        string? PartyTypeCodeText_BTP = BTP.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";
                        string? PartyID_BTP = BTP.Value<JToken>("PartyID")?.ToString() ?? " ";
                        string? AddressHostUUID_BTP = BTP.Value<JToken>("AddressHostUUID")?.ToString() ?? " ";
                        string? AddressHostTypeCode_BTP = BTP.Value<JToken>("AddressHostTypeCode")?.ToString() ?? " ";
                        string? AddressHostTypeCodeText_BTP = BTP.Value<JToken>("AddressHostTypeCodeText")?.ToString() ?? " ";

                        JToken text = data.Value<JToken>("TextContent");
                        string? Text_TypeCode = " ";
                        string? Text_ObjectID = " ";
                        string? Text_ParentObjectID = " ";
                        string? Text_Content = " ";
                        string? Text_TypeCodeText = " ";
                        if (text.Count() > 0)
                        {
                            foreach (JObject text2 in text)
                            {
                                Text_TypeCode = text2.Value<JToken>("TypeCode")?.ToString() ?? " ";
                                if (Text_TypeCode != "10024")
                                    continue;
                                Text_ObjectID = text2.Value<JToken>("ObjectID")?.ToString() ?? " ";
                                Text_ParentObjectID = text2.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                                Text_Content = text2.Value<JToken>("Text")?.ToString() ?? " ";
                                Text_TypeCodeText = text2.Value<JToken>("TypeCodeText")?.ToString() ?? " ";
                            }
                        }

                        // Fetch Rate
                        decimal? exchangeRate = 0;
                        DateTime? exchangeDate = DateTime.MinValue;

                        // Get exchange rate
                        using (HttpClient clientRate = new HttpClient()) {
                            clientRate.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                            string uriRateTarget = String.Format(param.uriAPI["ExchangeRate"], ID);

                            var responseRateTask = clientRate.GetAsync(uriRateTarget);
                            responseRateTask.Wait();

                            var resultRate = responseRateTask.Result;

                            if (resultRate.IsSuccessStatusCode)
                            {
                                var messageRate = resultRate.Content.ReadAsStringAsync();
                                messageRate.Wait();

                                string jsonRawRate = messageRate.Result;
                                JObject jsonResponseRate = JObject.Parse(jsonRawRate);
                                JArray jsonRateEnumerableData = (JArray)jsonResponseRate["d"]["results"];

                                if (jsonRateEnumerableData.Count > 0) {
                                    exchangeRate = jsonRateEnumerableData[0].Value<decimal?>("Rate") ?? 0;
                                    exchangeDate = jsonRateEnumerableData[0].Value<DateTime?>("CurrencyConversionDate");
                                }
                            }

                        }

                        var existingInvoice = taxcontext.CustInvoice.SingleOrDefault(c => c.ObjectID == ObjectID);
                        //var existingInvoiceItem = taxcontext.CustInvoiceItem.SingleOrDefault(c => c.Item_InvID == ID);

                        int CurrentDay = CurrentDate.Day;
                        int CurrentMonth = CurrentDate.Month;
                        int CurrentYear = CurrentDate.Year;


                        var UpdateFlag = 0;
                        var m = 0;
                        if ((LastModifiedDate == CurrentDay && LastModifiedMonth == CurrentMonth && LastModifiedYear == CurrentYear) || (ReleaseStatusCode.Equals("4") || ReleaseStatusCode.Equals("5"))) {
                            UpdateFlag = 1;


                        };

                        if (existingInvoice != null)
                        {
                            if (UpdateFlag == 1)
                            {
                                existingInvoice.exchangeRate = exchangeRate;
                                existingInvoice.exchangeDate = exchangeDate;

                                existingInvoice.ObjectID = ObjectID;
                                existingInvoice.Date = Date;
                                existingInvoice.InvID = ID;
                                existingInvoice.ReferenceBusinessTransactionDocumentID = ReferenceBusinessTransactionDocumentID;
                                existingInvoice.ProcessingTypeCode = ProcessingTypeCode;
                                existingInvoice.ProcessingTypeCodeText = ProcessingTypeCodeText;
                                existingInvoice.ReleaseStatusCode = ReleaseStatusCode;
                                existingInvoice.ReleaseStatusCodeText = ReleaseStatusCodeText;

                                // Be CI -> Customer Invoice in Processing TypeCode
                                if (!existingInvoice.ProcessingTypeCode.Equals("CI") || !existingInvoice.ReleaseStatusCode.Equals("3") || !(ReleaseStatusCode.Equals("4") || !(ReleaseStatusCode.Equals("5"))))
                                {
                                    continue;

                                }
                                existingInvoice.TypeCode = TypeCode;
                                existingInvoice.TypeCodeText = TypeCodeText;
                                existingInvoice.CancellationDocumentIndicator = CancellationDocumentIndicator;
                                existingInvoice.DeviatingPostingDate = DeviatingPostingDate;
                                existingInvoice.CreationDateTime = CreationDateTime;
                                existingInvoice.ConsistencyStatusCode = ConsistencyStatusCode;
                                existingInvoice.ConsistencyStatusCodeText = ConsistencyStatusCodeText;

                                existingInvoice.ApprovalStatusCode = ApprovalStatusCode;
                                existingInvoice.ApprovalStatusCodeText = ApprovalStatusCodeText;
                                existingInvoice.TotalGrossAmount = TotalGrossAmount;
                                existingInvoice.TotalGrossAmountCurrencyCode = TotalGrossAmountCurrencyCode;
                                existingInvoice.TotalGrossAmountCurrencyCodeText = TotalGrossAmountCurrencyCodeText;
                                existingInvoice.TotalNetAmount = TotalNetAmount;
                                existingInvoice.TotalNetAmountCurrencyCode = TotalNetAmountCurrencyCode;
                                existingInvoice.TotalNetAmountCurrencyCodeText = TotalNetAmountCurrencyCodeText;
                                existingInvoice.TotalTaxAmount = TotalTaxAmount;
                                existingInvoice.TotalTaxAmountCurrencyCode = TotalTaxAmountCurrencyCode;
                                existingInvoice.TotalTaxAmountCurrencyCodeText = TotalTaxAmountCurrencyCodeText;
                                existingInvoice.TextExistsIndicator = TextExistsIndicator;
                                existingInvoice.UUID = UUID;
                                existingInvoice.LegalID = LegalID;
                                existingInvoice.AccountsReceivableDueItemTypeCode = AccountsReceivableDueItemTypeCode;
                                existingInvoice.AccountsReceivableDueItemTypeCodeText = AccountsReceivableDueItemTypeCodeText;
                                existingInvoice.LastChangeDateTime = LastChangeDateTime;
                                existingInvoice.TransferLocationName = TransferLocationName;
                                existingInvoice.ClassificationCode = ClassificationCode;
                                existingInvoice.ClassificationCodeText = ClassificationCodeText;
                                existingInvoice.CurrencyCode = CurrencyCode;
                                existingInvoice.CurrencyCodeText = CurrencyCodeText;
                                existingInvoice.LastChangeDateTime = LastChangeDateTime;
                                existingInvoice.pc_ObjectID = ObjectID_PaymentControl;
                                existingInvoice.pc_ParentObjectID = ParentObjectID_PaymentControl;
                                existingInvoice.pc_PaymentReferenceID = PaymentReferenceID_PaymentControl;
                                existingInvoice.pc_PaymentReferenceTypeCode = PaymentReferenceTypeCode_PaymentControl;
                                existingInvoice.pc_PaymentReferenceTypeCodeText = PaymentReferenceTypeCodeText_PaymentControl;
                                existingInvoice.pc_PaymentFormCode = PaymentFormCode_PaymentControl;
                                existingInvoice.pc_PaymentFormCodeText = PaymentFormCodeText_PaymentControl;
                                existingInvoice.bp_ObjectID = ObjectID_BuyerParty;
                                existingInvoice.bp_ParentObjectID = ParentObjectID_BuyerParty;
                                existingInvoice.bp_PartyID = PartyID_BuyerParty;
                                existingInvoice.bp_FormattedName = FormattedName_BPName;
                                existingInvoice.bp_FormattedPostalAddressDescription = FormattedPostalAddressDescription_BPFormattedAddress;
                                //IP 1
                                existingInvoice.ip_ObjectID = ObjectID_IP[0];
                                existingInvoice.ip_ParentObjectID = ParentObjectID_IP[0];
                                existingInvoice.ip_PartyID = PartyID_IP[0];
                                existingInvoice.ip_PartyTypeCode = PartyTypeCode_IP[0];
                                existingInvoice.ip_PartyTypeCodeText = PartyTypeCodeText_IP[0];
                                existingInvoice.ip_RoleCode = RoleCode_IP[0];
                                existingInvoice.ip_RoleCodeText = RoleCodeText_IP[0];
                                existingInvoice.ip_FormattedName = FormattedName_IPName[0];
                                existingInvoice.ip_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[0];
                                //IP 2
                                if (ObjectID_IP[1] != null)
                                {
                                    existingInvoice.ip2_ObjectID = ObjectID_IP[1];
                                    existingInvoice.ip2_ParentObjectID = ParentObjectID_IP[1];
                                    existingInvoice.ip2_PartyID = PartyID_IP[1];
                                    existingInvoice.ip2_PartyTypeCode = PartyTypeCode_IP[1];
                                    existingInvoice.ip2_PartyTypeCodeText = PartyTypeCodeText_IP[1];
                                    existingInvoice.ip2_RoleCode = RoleCode_IP[1];
                                    existingInvoice.ip2_RoleCodeText = RoleCodeText_IP[1];
                                    existingInvoice.ip2_FormattedName = FormattedName_IPName[1];
                                    existingInvoice.ip2_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[1];
                                }
                                //IP 3
                                if (ObjectID_IP[2] != null)
                                {
                                    existingInvoice.ip3_ObjectID = ObjectID_IP[2];
                                    existingInvoice.ip3_ParentObjectID = ParentObjectID_IP[2];
                                    existingInvoice.ip3_PartyID = PartyID_IP[2];
                                    existingInvoice.ip3_PartyTypeCode = PartyTypeCode_IP[2];
                                    existingInvoice.ip3_PartyTypeCodeText = PartyTypeCodeText_IP[2];
                                    existingInvoice.ip3_RoleCode = RoleCode_IP[2];
                                    existingInvoice.ip3_RoleCodeText = RoleCodeText_IP[2];
                                    existingInvoice.ip3_FormattedName = FormattedName_IPName[2];
                                    existingInvoice.ip3_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[2];
                                }
                                //IP 4
                                if (ObjectID_IP[3] != null)
                                {
                                    existingInvoice.ip4_ObjectID = ObjectID_IP[3];
                                    existingInvoice.ip4_ParentObjectID = ParentObjectID_IP[3];
                                    existingInvoice.ip4_PartyID = PartyID_IP[3];
                                    existingInvoice.ip4_PartyTypeCode = PartyTypeCode_IP[3];
                                    existingInvoice.ip4_PartyTypeCodeText = PartyTypeCodeText_IP[3];
                                    existingInvoice.ip4_RoleCode = RoleCode_IP[3];
                                    existingInvoice.ip4_RoleCodeText = RoleCodeText_IP[3];
                                    existingInvoice.ip4_FormattedName = FormattedName_IPName[3];
                                    existingInvoice.ip4_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[3];
                                }
                                existingInvoice.cdt_ObjectID = ObjectID_CDT;
                                existingInvoice.cdt_ParentObjectID = ParentObjectID_CDT;
                                existingInvoice.cdt_PaymentTermsCode = PaymentTermsCode_CDT;
                                existingInvoice.cdt_PaymentTermsCodeText = PaymentTermsCodeText_CDT;
                                existingInvoice.cdt_FullPaymentEndDate = FullPaymentEndDate_CDT;
                                existingInvoice.cdt_PaymentBaselineDate = PaymentBaselineDate_CDT;
                                existingInvoice.patc_ObjectID = ObjectID_PATC;
                                existingInvoice.patc_ParentObjectID = ParentObjectID_PATC;
                                existingInvoice.patc_CurrencyCode = CurrencyCode_PATC;
                                existingInvoice.patc_CurrencyCodeText = CurrencyCodeText_PATC;
                                existingInvoice.patc_PricingProcedureCode = PricingProcedureCode_PATC;
                                existingInvoice.patc_PricingProcedureCodeText = PricingProcedureCodeText_PATC;
                                existingInvoice.bfp_ObjectID = ObjectID_BFP;
                                existingInvoice.bfp_ParentObjectID = ParentObjectID_BFP;
                                existingInvoice.bfp_PartyTypeCode = PartyTypeCode_BFP;
                                existingInvoice.bfp_PartyTypeCodeText = PartyTypeCodeText_BFP;
                                existingInvoice.bfp_PartyID = PartyID_BFP;
                                existingInvoice.bfp_PartyUUID = PartyUUID_BFP;
                                existingInvoice.bfp_RoleCategoryCode = RoleCategoryCode_BFP;
                                existingInvoice.bfp_RoleCategoryCodeText = RoleCategoryCodeText_BFP;
                                existingInvoice.bfp_RoleCode = RoleCode_BFP;
                                existingInvoice.bfp_RoleCodeText = RoleCodeText_BFP;
                                existingInvoice.bfp_AddressHostTypeCode = AddressHostTypeCode_BFP;
                                existingInvoice.bfp_AddressHostTypeCodeText = AddressHostTypeCodeText_BFP;
                                existingInvoice.bfp_AddressHostUUID = AddressHostUUID_BFP;
                                existingInvoice.btp_ObjectID = ObjectID_BTP;
                                existingInvoice.btp_ParentObjectID = ParentObjectID_BTP;
                                existingInvoice.btp_PartyUUID = PartyID_BTP;
                                existingInvoice.btp_RoleCategoryCode = RoleCategoryCode_BTP;
                                existingInvoice.btp_RoleCategoryCodeText = RoleCategoryCodeText_BTP;
                                existingInvoice.btp_RoleCode = RoleCode_BTP;
                                existingInvoice.btp_RoleCodeText = RoleCodeText_BTP;
                                existingInvoice.btp_PartyTypeCode = PartyTypeCode_BTP;
                                existingInvoice.btp_PartyTypeCodeText = PartyTypeCodeText_BTP;
                                existingInvoice.btp_PartyID = PartyID_BTP;
                                existingInvoice.btp_AddressHostUUID = AddressHostUUID_BTP;
                                existingInvoice.btp_AddressHostTypeCode = AddressHostTypeCode_BTP;
                                existingInvoice.btp_AddressHostTypeCodeText = AddressHostTypeCodeText_BTP;
                                existingInvoice.text_ObjectID = Text_ObjectID;
                                existingInvoice.text_ParentObjectID = Text_ParentObjectID;
                                existingInvoice.text_Content = Text_Content;
                                existingInvoice.text_TypeCode = Text_TypeCode;
                                existingInvoice.text_TypeCodeText = Text_TypeCodeText;
                                foreach (var item in itemArray)
                                {
                                    CustInvoiceItem existingcustomerinvoiceitem = new CustInvoiceItem();
                                    if (item == null)
                                    {
                                        break;
                                    }

                                    var GeneralItem = new Dictionary<string, object>();
                                    var Calculation = new Dictionary<string, object>();
                                    var Reference = new Dictionary<string, object>();
                                    var MainPrice = new Dictionary<string, object>();
                                    var Tax = new Dictionary<string, object>();
                                    var Text = new Dictionary<string, object>();

                                    foreach (var entry in item)
                                    {
                                        if (entry["Type"].Equals("cust.Item"))
                                        {
                                            GeneralItem = entry;
                                            continue;
                                        }

                                        if (entry["Type"].Equals("cust.ItemPriceAndTaxCalculation"))
                                        {
                                            Calculation = entry;
                                            continue;
                                        }

                                        if (entry["Type"].Equals("cust.ItemBusinessTransactionDocumentReference"))
                                        {
                                            Reference = entry;
                                            continue;
                                        }

                                        if (entry["Type"].Equals("cust.ItemMainPrice"))
                                        {
                                            MainPrice = entry;
                                            continue;
                                        }

                                        if (entry["Type"].Equals("cust.ItemText"))
                                        {
                                            Text = entry;
                                            continue;
                                        }
                                        if (entry["Type"].Equals("cust.ItemTaxDetail"))
                                        {
                                            Tax = entry;
                                            continue;
                                        }
                                    }

                                    if (GeneralItem.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.Item_ObjectID = GeneralItem["ObjectID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ParentObjectID = GeneralItem["ParentObjectID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ID = GeneralItem["ID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_InvID = GeneralItem["InvID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProcessingTypeCode = GeneralItem["ProcessingTypeCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProcessingTypeCodeText = GeneralItem["ProcessingTypeCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProductID = GeneralItem["ProductID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProductTypeCode = GeneralItem["ProductTypeCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProductTypeCodeText = GeneralItem["ProductTypeCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_CashDiscountDeductibleIndicator = GeneralItem["CashDiscountDeductibleIndicator_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_Description = GeneralItem["Description_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_Quantity = (decimal?)(GeneralItem["Quantity_Item"]);
                                        existingcustomerinvoiceitem.Item_QuantityUnitCode = GeneralItem["QuantityUnitCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_QuantityUnitCodeText = GeneralItem["QuantityUnitCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_GrossAmount = (decimal?)(GeneralItem["GrossAmount_Item"]);
                                        existingcustomerinvoiceitem.Item_GrossAmountCurrencyCode = GeneralItem["GrossAmountCurrencyCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_GrossAmountCurrencyCodeText = GeneralItem["GrossAmountCurrencyCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_NetAmount = (decimal?)(GeneralItem["NetAmount_Item"]);
                                        existingcustomerinvoiceitem.Item_NetAmountCurrencyCode = GeneralItem["NetAmountCurrencyCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_NetAmountCurrencyCodeText = GeneralItem["NetAmountCurrencyCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_TaxAmount = (decimal?)(GeneralItem["TaxAmount_Item"]);
                                        existingcustomerinvoiceitem.Item_TaxAmountCurrencyCode = GeneralItem["TaxAmountCurrencyCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_TaxAmountCurrencyCodeText = GeneralItem["TaxAmountCurrencyCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProvisionStartDate = (DateTime?)(GeneralItem["ProvisionStartDate_Item"]);
                                        existingcustomerinvoiceitem.Item_ProvisionDate = (DateTime?)(GeneralItem["ProvisionDate_Item"]);
                                        existingcustomerinvoiceitem.Item_SalesOrganisationID = GeneralItem["SalesOrganisationID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_DistributionChannelCode = GeneralItem["DistributionChannelCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_DistributionChannelCodeText = GeneralItem["DistributionChannelCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_SalesOrganisationUUID = GeneralItem["SalesOrganisationUUID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_PartyID = GeneralItem["PartyID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_PartyUUID = GeneralItem["PartyUUID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCategoryCode = GeneralItem["RoleCategoryCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCategoryCodeText = GeneralItem["RoleCategoryCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCode = GeneralItem["RoleCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCode1Text = GeneralItem["RoleCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_PartyID1 = GeneralItem["PartyID1_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_PartyUUID1 = GeneralItem["PartyUUID1_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCategoryCode1Text = GeneralItem["RoleCategoryCode1Text_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCode1 = GeneralItem["RoleCode1_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCode1Text = GeneralItem["RoleCode1Text_Item"].ToString();
                                    }

                                    if (Calculation.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemPATC_ObjectID = Calculation["ObjectID_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_ParentObjectID = Calculation["ParentObjectID_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_CountryCode = Calculation["CountryCode_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_CountryCodeText = Calculation["CountryCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_TaxJurisdictionCode = Calculation["TaxJurisdictionCode_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_TaxJurisdictionCodeText = Calculation["TaxJurisdictionCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_RegisterDateTime = (DateTime?)(Calculation["RegisterDateTime_Item"]);
                                        existingcustomerinvoiceitem.ItemPATC_TaxationCharacteristicsCode = Calculation["TaxationCharacteristicsCode_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_TaxationCharacteristicsCodeText = Calculation["TaxationCharacteristicsCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_WTaxationCharacteristicsCode = Calculation["WithholdingTaxationCharacteristicsCode_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_WTaxationCharacteristicsCodeText = Calculation["WithholdingTaxationCharacteristicsCodeText_Item"].ToString();
                                    }
                                    if (Tax.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemTAX_ObjectID = Tax["ObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_ParentObjectID = Tax["ParentObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_TypeCode = Tax["TypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_TypeCodeText = Tax["TypeCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_RateTypeCode = Tax["RateTypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_RateTypeCodeText = Tax["RateTypeCodeText"].ToString();
                                    }

                                    if (Reference.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemBTDR_ObjectID = Reference["ObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ParentObjectID = Reference["ParentObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_RelationshipRoleCode = Reference["RelationshipRoleCode"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_RelationshipRoleCodeText = Reference["RelationshipRoleCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ID = Reference["ID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_DeliveryNoteID = Reference["OutboundDeliveryID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_SalesOrderID = Reference["SalesOrderID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ItemID = Reference["ItemID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ItemTypeCode = Reference["ItemTypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ItemTypeCodeText = Reference["ItemTypeCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_TypeCode = Reference["TypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_TypeCodeText = Reference["TypeCodeText"].ToString();
                                    }

                                    if (MainPrice.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemMP_ObjectID = MainPrice["ObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_ParentObjectID = MainPrice["ParentObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_CalculatedAmount = (decimal?)(MainPrice["CalculatedAmount"]);
                                        existingcustomerinvoiceitem.ItemMP_CurrencyCode = MainPrice["CurrencyCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_CurrencyCodeText = MainPrice["CurrencyCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_Amount = (decimal?)(MainPrice["Amount"]);
                                        existingcustomerinvoiceitem.ItemMP_currencyCode1 = MainPrice["CurrencyCode1"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_currencyCode1Text = MainPrice["CurrencyCodeText1"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_Quantity = (decimal?)(MainPrice["Quantity"]);
                                        existingcustomerinvoiceitem.ItemMP_unitCode = MainPrice["unitCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_unitCodeText = MainPrice["unitCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_Description = MainPrice["Description"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_EffectiveIndicator = MainPrice["EffectiveIndicator"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_InactivityReasonCode = MainPrice["InactivityReasonCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_InactivityReasonCodeText = MainPrice["InactivityReasonCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_ManuallyChangedIndicator = MainPrice["ManuallyChangedIndicator"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_BaseDecimalValue = (decimal?)(MainPrice["BaseDecimalValue"]);
                                        existingcustomerinvoiceitem.ItemMP_BaseMeasureUnitCode = MainPrice["BaseMeasureUnitCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_BaseMeasureUnitCodeText = MainPrice["BaseMeasureUnitCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_DecimalValue = (decimal?)(MainPrice["DecimalValue"]);
                                        existingcustomerinvoiceitem.ItemMP_TypeCode = MainPrice["TypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_TypeCodeText = MainPrice["TypeCodeText"].ToString();
                                    }

                                    if (Text.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemText_ObjectID = Text["ObjectID"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_ParentObjectID = Text["ParentObjectID"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_Content = Text["Text"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_LanguageCode = Text["LanguageCode"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_LanguageCodeText = Text["LanguageCodeText"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_TypeCode = Text["TypeCode"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_TypeCodeText = Text["TypeCodeText"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_AuthorUUID = Text["AuthorUUID"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_AuthorName = Text["AuthorName"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_CreatedOn = (DateTime?)Text["CreatedOn"] ?? DateTime.MinValue;
                                        existingcustomerinvoiceitem.ItemText_CreatedBy = Text["CreatedBy"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_UpdatedOn = (DateTime?)Text["UpdatedOn"] ?? DateTime.MinValue;
                                        existingcustomerinvoiceitem.ItemText_LastUpdatedBy = Text["LastUpdatedBy"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_FormattedText = Text["FormattedText"]?.ToString() ?? " ";
                                    }

                                    taxcontext.CustInvoiceItem.Add(existingcustomerinvoiceitem);
                                }

                                taxcontext.CustInvoice.Add(existingInvoice);
                                incNumber++;
                            }
                        }
                        else
                        {
                            customerinvoice.exchangeRate = exchangeRate;
                            customerinvoice.exchangeDate = exchangeDate;

                            customerinvoice.ObjectID = ObjectID;
                            customerinvoice.Date = Date;
                            customerinvoice.InvID = ID;
                            customerinvoice.ReferenceBusinessTransactionDocumentID = ReferenceBusinessTransactionDocumentID;
                            customerinvoice.ProcessingTypeCode = ProcessingTypeCode;
                            customerinvoice.ProcessingTypeCodeText = ProcessingTypeCodeText;
                            customerinvoice.ReleaseStatusCode = ReleaseStatusCode;
                            customerinvoice.ReleaseStatusCodeText = ReleaseStatusCodeText;

                            // Be CI -> Customer Invoice in Processing TypeCode
                            if (!customerinvoice.ProcessingTypeCode.Equals("CI") || !customerinvoice.ReleaseStatusCode.Equals("3")) {
                                continue;

                            }
                            customerinvoice.TypeCode = TypeCode;
                            customerinvoice.TypeCodeText = TypeCodeText;
                            customerinvoice.CancellationDocumentIndicator = CancellationDocumentIndicator;
                            customerinvoice.DeviatingPostingDate = DeviatingPostingDate;
                            customerinvoice.CreationDateTime = CreationDateTime;
                            customerinvoice.ConsistencyStatusCode = ConsistencyStatusCode;
                            customerinvoice.ConsistencyStatusCodeText = ConsistencyStatusCodeText;

                            customerinvoice.ApprovalStatusCode = ApprovalStatusCode;
                            customerinvoice.ApprovalStatusCodeText = ApprovalStatusCodeText;
                            customerinvoice.TotalGrossAmount = TotalGrossAmount;
                            customerinvoice.TotalGrossAmountCurrencyCode = TotalGrossAmountCurrencyCode;
                            customerinvoice.TotalGrossAmountCurrencyCodeText = TotalGrossAmountCurrencyCodeText;
                            customerinvoice.TotalNetAmount = TotalNetAmount;
                            customerinvoice.TotalNetAmountCurrencyCode = TotalNetAmountCurrencyCode;
                            customerinvoice.TotalNetAmountCurrencyCodeText = TotalNetAmountCurrencyCodeText;
                            customerinvoice.TotalTaxAmount = TotalTaxAmount;
                            customerinvoice.TotalTaxAmountCurrencyCode = TotalTaxAmountCurrencyCode;
                            customerinvoice.TotalTaxAmountCurrencyCodeText = TotalTaxAmountCurrencyCodeText;
                            customerinvoice.TextExistsIndicator = TextExistsIndicator;
                            customerinvoice.UUID = UUID;
                            customerinvoice.LegalID = LegalID;
                            customerinvoice.AccountsReceivableDueItemTypeCode = AccountsReceivableDueItemTypeCode;
                            customerinvoice.AccountsReceivableDueItemTypeCodeText = AccountsReceivableDueItemTypeCodeText;
                            customerinvoice.LastChangeDateTime = LastChangeDateTime;
                            customerinvoice.TransferLocationName = TransferLocationName;
                            customerinvoice.ClassificationCode = ClassificationCode;
                            customerinvoice.ClassificationCodeText = ClassificationCodeText;
                            customerinvoice.CurrencyCode = CurrencyCode;
                            customerinvoice.CurrencyCodeText = CurrencyCodeText;
                            customerinvoice.LastChangeDateTime = LastChangeDateTime;
                            customerinvoice.pc_ObjectID = ObjectID_PaymentControl;
                            customerinvoice.pc_ParentObjectID = ParentObjectID_PaymentControl;
                            customerinvoice.pc_PaymentReferenceID = PaymentReferenceID_PaymentControl;
                            customerinvoice.pc_PaymentReferenceTypeCode = PaymentReferenceTypeCode_PaymentControl;
                            customerinvoice.pc_PaymentReferenceTypeCodeText = PaymentReferenceTypeCodeText_PaymentControl;
                            customerinvoice.pc_PaymentFormCode = PaymentFormCode_PaymentControl;
                            customerinvoice.pc_PaymentFormCodeText = PaymentFormCodeText_PaymentControl;
                            customerinvoice.bp_ObjectID = ObjectID_BuyerParty;
                            customerinvoice.bp_ParentObjectID = ParentObjectID_BuyerParty;
                            customerinvoice.bp_PartyID = PartyID_BuyerParty;
                            customerinvoice.bp_FormattedName = FormattedName_BPName;
                            customerinvoice.bp_FormattedPostalAddressDescription = FormattedPostalAddressDescription_BPFormattedAddress;
                            //IP 1
                            customerinvoice.ip_ObjectID = ObjectID_IP[0];
                            customerinvoice.ip_ParentObjectID = ParentObjectID_IP[0];
                            customerinvoice.ip_PartyID = PartyID_IP[0];
                            customerinvoice.ip_PartyTypeCode = PartyTypeCode_IP[0];
                            customerinvoice.ip_PartyTypeCodeText = PartyTypeCodeText_IP[0];
                            customerinvoice.ip_RoleCode = RoleCode_IP[0];
                            customerinvoice.ip_RoleCodeText = RoleCodeText_IP[0];
                            customerinvoice.ip_FormattedName = FormattedName_IPName[0];
                            customerinvoice.ip_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[0];
                            //IP 2
                            if (ObjectID_IP[1] != null)
                            {
                                customerinvoice.ip2_ObjectID = ObjectID_IP[1];
                                customerinvoice.ip2_ParentObjectID = ParentObjectID_IP[1];
                                customerinvoice.ip2_PartyID = PartyID_IP[1];
                                customerinvoice.ip2_PartyTypeCode = PartyTypeCode_IP[1];
                                customerinvoice.ip2_PartyTypeCodeText = PartyTypeCodeText_IP[1];
                                customerinvoice.ip2_RoleCode = RoleCode_IP[1];
                                customerinvoice.ip2_RoleCodeText = RoleCodeText_IP[1];
                                customerinvoice.ip2_FormattedName = FormattedName_IPName[1];
                                customerinvoice.ip2_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[1];
                            }
                            //IP 3
                            if (ObjectID_IP[2] != null)
                            {
                                customerinvoice.ip3_ObjectID = ObjectID_IP[2];
                                customerinvoice.ip3_ParentObjectID = ParentObjectID_IP[2];
                                customerinvoice.ip3_PartyID = PartyID_IP[2];
                                customerinvoice.ip3_PartyTypeCode = PartyTypeCode_IP[2];
                                customerinvoice.ip3_PartyTypeCodeText = PartyTypeCodeText_IP[2];
                                customerinvoice.ip3_RoleCode = RoleCode_IP[2];
                                customerinvoice.ip3_RoleCodeText = RoleCodeText_IP[2];
                                customerinvoice.ip3_FormattedName = FormattedName_IPName[2];
                                customerinvoice.ip3_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[2];
                            }
                            //IP 4
                            if (ObjectID_IP[3] != null)
                            {
                                customerinvoice.ip4_ObjectID = ObjectID_IP[3];
                                customerinvoice.ip4_ParentObjectID = ParentObjectID_IP[3];
                                customerinvoice.ip4_PartyID = PartyID_IP[3];
                                customerinvoice.ip4_PartyTypeCode = PartyTypeCode_IP[3];
                                customerinvoice.ip4_PartyTypeCodeText = PartyTypeCodeText_IP[3];
                                customerinvoice.ip4_RoleCode = RoleCode_IP[3];
                                customerinvoice.ip4_RoleCodeText = RoleCodeText_IP[3];
                                customerinvoice.ip4_FormattedName = FormattedName_IPName[3];
                                customerinvoice.ip4_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[3];
                            }
                            customerinvoice.cdt_ObjectID = ObjectID_CDT;
                            customerinvoice.cdt_ParentObjectID = ParentObjectID_CDT;
                            customerinvoice.cdt_PaymentTermsCode = PaymentTermsCode_CDT;
                            customerinvoice.cdt_PaymentTermsCodeText = PaymentTermsCodeText_CDT;
                            customerinvoice.cdt_FullPaymentEndDate = FullPaymentEndDate_CDT;
                            customerinvoice.cdt_PaymentBaselineDate = PaymentBaselineDate_CDT;
                            customerinvoice.patc_ObjectID = ObjectID_PATC;
                            customerinvoice.patc_ParentObjectID = ParentObjectID_PATC;
                            customerinvoice.patc_CurrencyCode = CurrencyCode_PATC;
                            customerinvoice.patc_CurrencyCodeText = CurrencyCodeText_PATC;
                            customerinvoice.patc_PricingProcedureCode = PricingProcedureCode_PATC;
                            customerinvoice.patc_PricingProcedureCodeText = PricingProcedureCodeText_PATC;
                            customerinvoice.bfp_ObjectID = ObjectID_BFP;
                            customerinvoice.bfp_ParentObjectID = ParentObjectID_BFP;
                            customerinvoice.bfp_PartyTypeCode = PartyTypeCode_BFP;
                            customerinvoice.bfp_PartyTypeCodeText = PartyTypeCodeText_BFP;
                            customerinvoice.bfp_PartyID = PartyID_BFP;
                            customerinvoice.bfp_PartyUUID = PartyUUID_BFP;
                            customerinvoice.bfp_RoleCategoryCode = RoleCategoryCode_BFP;
                            customerinvoice.bfp_RoleCategoryCodeText = RoleCategoryCodeText_BFP;
                            customerinvoice.bfp_RoleCode = RoleCode_BFP;
                            customerinvoice.bfp_RoleCodeText = RoleCodeText_BFP;
                            customerinvoice.bfp_AddressHostTypeCode = AddressHostTypeCode_BFP;
                            customerinvoice.bfp_AddressHostTypeCodeText = AddressHostTypeCodeText_BFP;
                            customerinvoice.bfp_AddressHostUUID = AddressHostUUID_BFP;
                            customerinvoice.btp_ObjectID = ObjectID_BTP;
                            customerinvoice.btp_ParentObjectID = ParentObjectID_BTP;
                            customerinvoice.btp_PartyUUID = PartyID_BTP;
                            customerinvoice.btp_RoleCategoryCode = RoleCategoryCode_BTP;
                            customerinvoice.btp_RoleCategoryCodeText = RoleCategoryCodeText_BTP;
                            customerinvoice.btp_RoleCode = RoleCode_BTP;
                            customerinvoice.btp_RoleCodeText = RoleCodeText_BTP;
                            customerinvoice.btp_PartyTypeCode = PartyTypeCode_BTP;
                            customerinvoice.btp_PartyTypeCodeText = PartyTypeCodeText_BTP;
                            customerinvoice.btp_PartyID = PartyID_BTP;
                            customerinvoice.btp_AddressHostUUID = AddressHostUUID_BTP;
                            customerinvoice.btp_AddressHostTypeCode = AddressHostTypeCode_BTP;
                            customerinvoice.btp_AddressHostTypeCodeText = AddressHostTypeCodeText_BTP;
                            customerinvoice.text_ObjectID = Text_ObjectID;
                            customerinvoice.text_ParentObjectID = Text_ParentObjectID;
                            customerinvoice.text_Content = Text_Content;
                            customerinvoice.text_TypeCode = Text_TypeCode;
                            customerinvoice.text_TypeCodeText = Text_TypeCodeText;
                            foreach (var item in itemArray)
                            {
                                CustInvoiceItem customerinvoiceitem = new CustInvoiceItem();
                                if (item == null)
                                {
                                    break;
                                }

                                var GeneralItem = new Dictionary<string, object>();
                                var Calculation = new Dictionary<string, object>();
                                var Reference = new Dictionary<string, object>();
                                var MainPrice = new Dictionary<string, object>();
                                var Tax = new Dictionary<string, object>();
                                var Text = new Dictionary<string, object>();

                                foreach (var entry in item)
                                {
                                    if (entry["Type"].Equals("cust.Item"))
                                    {
                                        GeneralItem = entry;
                                        continue;
                                    }

                                    if (entry["Type"].Equals("cust.ItemPriceAndTaxCalculation"))
                                    {
                                        Calculation = entry;
                                        continue;
                                    }

                                    if (entry["Type"].Equals("cust.ItemBusinessTransactionDocumentReference"))
                                    {
                                        Reference = entry;
                                        continue;
                                    }

                                    if (entry["Type"].Equals("cust.ItemMainPrice"))
                                    {
                                        MainPrice = entry;
                                        continue;
                                    }

                                    if (entry["Type"].Equals("cust.ItemText"))
                                    {
                                        Text = entry;
                                        continue;
                                    }
                                    if (entry["Type"].Equals("cust.ItemTaxDetail"))
                                    {
                                        Tax = entry;
                                        continue;
                                    }
                                }

                                if (GeneralItem.Count() > 0)
                                {
                                    customerinvoiceitem.Item_ObjectID = GeneralItem["ObjectID_Item"].ToString();
                                    customerinvoiceitem.Item_ParentObjectID = GeneralItem["ParentObjectID_Item"].ToString();
                                    customerinvoiceitem.Item_ID = GeneralItem["ID_Item"].ToString();
                                    customerinvoiceitem.Item_InvID = GeneralItem["InvID_Item"].ToString();
                                    customerinvoiceitem.Item_ProcessingTypeCode = GeneralItem["ProcessingTypeCode_Item"].ToString();
                                    customerinvoiceitem.Item_ProcessingTypeCodeText = GeneralItem["ProcessingTypeCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_ProductID = GeneralItem["ProductID_Item"].ToString();
                                    customerinvoiceitem.Item_ProductTypeCode = GeneralItem["ProductTypeCode_Item"].ToString();
                                    customerinvoiceitem.Item_ProductTypeCodeText = GeneralItem["ProductTypeCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_CashDiscountDeductibleIndicator = GeneralItem["CashDiscountDeductibleIndicator_Item"].ToString();
                                    customerinvoiceitem.Item_Description = GeneralItem["Description_Item"].ToString();
                                    customerinvoiceitem.Item_Quantity = (decimal?)(GeneralItem["Quantity_Item"]);
                                    customerinvoiceitem.Item_QuantityUnitCode = GeneralItem["QuantityUnitCode_Item"].ToString();
                                    customerinvoiceitem.Item_QuantityUnitCodeText = GeneralItem["QuantityUnitCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_GrossAmount = (decimal?)(GeneralItem["GrossAmount_Item"]);
                                    customerinvoiceitem.Item_GrossAmountCurrencyCode = GeneralItem["GrossAmountCurrencyCode_Item"].ToString();
                                    customerinvoiceitem.Item_GrossAmountCurrencyCodeText = GeneralItem["GrossAmountCurrencyCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_NetAmount = (decimal?)(GeneralItem["NetAmount_Item"]);
                                    customerinvoiceitem.Item_NetAmountCurrencyCode = GeneralItem["NetAmountCurrencyCode_Item"].ToString();
                                    customerinvoiceitem.Item_NetAmountCurrencyCodeText = GeneralItem["NetAmountCurrencyCode_Item"].ToString();
                                    customerinvoiceitem.Item_TaxAmount = (decimal?)(GeneralItem["TaxAmount_Item"]);
                                    customerinvoiceitem.Item_TaxAmountCurrencyCode = GeneralItem["TaxAmountCurrencyCode_Item"].ToString();
                                    customerinvoiceitem.Item_TaxAmountCurrencyCodeText = GeneralItem["TaxAmountCurrencyCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_ProvisionStartDate = (DateTime?)(GeneralItem["ProvisionStartDate_Item"]);
                                    customerinvoiceitem.Item_ProvisionDate = (DateTime?)(GeneralItem["ProvisionDate_Item"]);
                                    customerinvoiceitem.Item_SalesOrganisationID = GeneralItem["SalesOrganisationID_Item"].ToString();
                                    customerinvoiceitem.Item_DistributionChannelCode = GeneralItem["DistributionChannelCode_Item"].ToString();
                                    customerinvoiceitem.Item_DistributionChannelCodeText = GeneralItem["DistributionChannelCode_Item"].ToString();
                                    customerinvoiceitem.Item_SalesOrganisationUUID = GeneralItem["SalesOrganisationUUID_Item"].ToString();
                                    customerinvoiceitem.Item_PartyID = GeneralItem["PartyID_Item"].ToString();
                                    customerinvoiceitem.Item_PartyUUID = GeneralItem["PartyUUID_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCategoryCode = GeneralItem["RoleCategoryCode_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCategoryCodeText = GeneralItem["RoleCategoryCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCode = GeneralItem["RoleCode_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCode1Text = GeneralItem["RoleCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_PartyID1 = GeneralItem["PartyID1_Item"].ToString();
                                    customerinvoiceitem.Item_PartyUUID1 = GeneralItem["PartyUUID1_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCategoryCode1Text = GeneralItem["RoleCategoryCode1Text_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCode1 = GeneralItem["RoleCode1_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCode1Text = GeneralItem["RoleCode1Text_Item"].ToString();
                                }

                                if (Calculation.Count() > 0)
                                {
                                    customerinvoiceitem.ItemPATC_ObjectID = Calculation["ObjectID_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_ParentObjectID = Calculation["ParentObjectID_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_CountryCode = Calculation["CountryCode_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_CountryCodeText = Calculation["CountryCodeText_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_TaxJurisdictionCode = Calculation["TaxJurisdictionCode_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_TaxJurisdictionCodeText = Calculation["TaxJurisdictionCodeText_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_RegisterDateTime = (DateTime?)(Calculation["RegisterDateTime_Item"]);
                                    customerinvoiceitem.ItemPATC_TaxationCharacteristicsCode = Calculation["TaxationCharacteristicsCode_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_TaxationCharacteristicsCodeText = Calculation["TaxationCharacteristicsCodeText_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_WTaxationCharacteristicsCode = Calculation["WithholdingTaxationCharacteristicsCode_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_WTaxationCharacteristicsCodeText = Calculation["WithholdingTaxationCharacteristicsCodeText_Item"].ToString();
                                }
                                if (Tax.Count() > 0)
                                {
                                    customerinvoiceitem.ItemTAX_ObjectID = Tax["ObjectID"].ToString();
                                    customerinvoiceitem.ItemTAX_ParentObjectID = Tax["ParentObjectID"].ToString();
                                    customerinvoiceitem.ItemTAX_TypeCode = Tax["TypeCode"].ToString();
                                    customerinvoiceitem.ItemTAX_TypeCodeText = Tax["TypeCodeText"].ToString();
                                    customerinvoiceitem.ItemTAX_RateTypeCode = Tax["RateTypeCode"].ToString();
                                    customerinvoiceitem.ItemTAX_RateTypeCodeText = Tax["RateTypeCodeText"].ToString();
                                }

                                if (Reference.Count() > 0)
                                {
                                    customerinvoiceitem.ItemBTDR_ObjectID = Reference["ObjectID"].ToString();
                                    customerinvoiceitem.ItemBTDR_ParentObjectID = Reference["ParentObjectID"].ToString();
                                    customerinvoiceitem.ItemBTDR_RelationshipRoleCode = Reference["RelationshipRoleCode"].ToString();
                                    customerinvoiceitem.ItemBTDR_RelationshipRoleCodeText = Reference["RelationshipRoleCodeText"].ToString();
                                    customerinvoiceitem.ItemBTDR_ID = Reference["ID"].ToString();
                                    customerinvoiceitem.ItemBTDR_DeliveryNoteID = Reference["OutboundDeliveryID"].ToString();
                                    customerinvoiceitem.ItemBTDR_SalesOrderID = Reference["SalesOrderID"].ToString();
                                    customerinvoiceitem.ItemBTDR_ItemID = Reference["ItemID"].ToString();
                                    customerinvoiceitem.ItemBTDR_ItemTypeCode = Reference["ItemTypeCode"].ToString();
                                    customerinvoiceitem.ItemBTDR_ItemTypeCodeText = Reference["ItemTypeCodeText"].ToString();
                                    customerinvoiceitem.ItemBTDR_TypeCode = Reference["TypeCode"].ToString();
                                    customerinvoiceitem.ItemBTDR_TypeCodeText = Reference["TypeCodeText"].ToString();
                                }

                                if (MainPrice.Count() > 0)
                                {
                                    customerinvoiceitem.ItemMP_ObjectID = MainPrice["ObjectID"].ToString();
                                    customerinvoiceitem.ItemMP_ParentObjectID = MainPrice["ParentObjectID"].ToString();
                                    customerinvoiceitem.ItemMP_CalculatedAmount = (decimal?)(MainPrice["CalculatedAmount"]);
                                    customerinvoiceitem.ItemMP_CurrencyCode = MainPrice["CurrencyCode"].ToString();
                                    customerinvoiceitem.ItemMP_CurrencyCodeText = MainPrice["CurrencyCodeText"].ToString();
                                    customerinvoiceitem.ItemMP_Amount = (decimal?)(MainPrice["Amount"]);
                                    customerinvoiceitem.ItemMP_currencyCode1 = MainPrice["CurrencyCode1"].ToString();
                                    customerinvoiceitem.ItemMP_currencyCode1Text = MainPrice["CurrencyCodeText1"].ToString();
                                    customerinvoiceitem.ItemMP_Quantity = (decimal?)(MainPrice["Quantity"]);
                                    customerinvoiceitem.ItemMP_unitCode = MainPrice["unitCode"].ToString();
                                    customerinvoiceitem.ItemMP_unitCodeText = MainPrice["unitCodeText"].ToString();
                                    customerinvoiceitem.ItemMP_Description = MainPrice["Description"].ToString();
                                    customerinvoiceitem.ItemMP_EffectiveIndicator = MainPrice["EffectiveIndicator"].ToString();
                                    customerinvoiceitem.ItemMP_InactivityReasonCode = MainPrice["InactivityReasonCode"].ToString();
                                    customerinvoiceitem.ItemMP_InactivityReasonCodeText = MainPrice["InactivityReasonCodeText"].ToString();
                                    customerinvoiceitem.ItemMP_ManuallyChangedIndicator = MainPrice["ManuallyChangedIndicator"].ToString();
                                    customerinvoiceitem.ItemMP_BaseDecimalValue = (decimal?)(MainPrice["BaseDecimalValue"]);
                                    customerinvoiceitem.ItemMP_BaseMeasureUnitCode = MainPrice["BaseMeasureUnitCode"].ToString();
                                    customerinvoiceitem.ItemMP_BaseMeasureUnitCodeText = MainPrice["BaseMeasureUnitCodeText"].ToString();
                                    customerinvoiceitem.ItemMP_DecimalValue = (decimal?)(MainPrice["DecimalValue"]);
                                    customerinvoiceitem.ItemMP_TypeCode = MainPrice["TypeCode"].ToString();
                                    customerinvoiceitem.ItemMP_TypeCodeText = MainPrice["TypeCodeText"].ToString();
                                }

                                if (Text.Count() > 0)
                                {
                                    customerinvoiceitem.ItemText_ObjectID = Text["ObjectID"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_ParentObjectID = Text["ParentObjectID"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_Content = Text["Text"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_LanguageCode = Text["LanguageCode"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_LanguageCodeText = Text["LanguageCodeText"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_TypeCode = Text["TypeCode"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_TypeCodeText = Text["TypeCodeText"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_AuthorUUID = Text["AuthorUUID"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_AuthorName = Text["AuthorName"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_CreatedOn = (DateTime?)Text["CreatedOn"] ?? DateTime.MinValue;
                                    customerinvoiceitem.ItemText_CreatedBy = Text["CreatedBy"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_UpdatedOn = (DateTime?)Text["UpdatedOn"] ?? DateTime.MinValue;
                                    customerinvoiceitem.ItemText_LastUpdatedBy = Text["LastUpdatedBy"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_FormattedText = Text["FormattedText"]?.ToString() ?? " ";
                                }

                                taxcontext.CustInvoiceItem.Add(customerinvoiceitem);
                            }

                            taxcontext.CustInvoice.Add(customerinvoice);
                            incNumber++;
                        }
                    }
                    skip += top;
                }

                taxcontext.SaveChanges();

                cntData = incNumber != 0 ? $"{incNumber} customer(s) updated." : "Data already in database.";

                if (incNumber > 0) {
                    // Task<(int statusCode, string result)> 
                    Task<int> processTask = DataProcessing.processCustInvoice(taxcontext);
                    processTask.Wait();

                    Task<int> processItem = DataProcessing.processCustInvoiceItem(taxcontext);
                    processItem.Wait();


                }
            }

            return cntData;
        }

        public string UpdateCustomerInvoiceV2_Safe(DateOnly tanggalDariString, DateOnly tanggalSampaiString) {
            string returnValue = "";
            lock (this.uls.__lockingObject) {

                returnValue = this.UpdateCustomerInvoiceV2(tanggalDariString, tanggalSampaiString);
            }

            return returnValue;
        }

        public string UpdateCustomerInvoiceV2(DateOnly tanggalDariString, DateOnly tanggalSampaiString)
        {
            int incNumber = 0;
            //int n = 0;
            string cntData = "";

            Parameters param = new Parameters();
            Utils utils = new Utils();


            // Good StatusCode
            List<string> allowedStatusCode = new List<string>() { "3", "4", "5" };


            using (var client = new HttpClient())
            {
                var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                int top = 100; // Number of records to retrieve in each request
                int skip = 0; // Number of records to skip

                bool moreRecords = true;
                DateTime date = DateTime.MinValue;
                DateTime CurrentDate = DateTime.Now;


                List<CustInvoice> db = new List<CustInvoice>();

                while (moreRecords)
                {
                    string filter = String.Format("&$expand=PaymentControl,BuyerParty,BuyerParty/BuyerPartyName,BuyerParty/BuyerPartyFormattedAddress,BusinessTransactionDocumentReference," +
                        "InvolvedParty,InvolvedParty/InvolvedPartyDisplayName,InvolvedParty/InvolvedPartyFormattedAddress,CashDiscountTerms,PriceAndTaxCalculation,Item,Item/ItemPriceAndTaxCalculation,Item/ItemPriceAndTaxCalculation/ItemMainPrice,Item/ItemBusinessTransactionDocumentReference," +
                        "Item/ItemOriginCustomerInvoiceItemReference,Item/ItemParty,Item/SalesUnitItemParty,Item/ItemText,BillFromParty,BillToParty,OriginCustomerInvoiceReference,TaxReportingUnitParty,TextContent,Item/ItemPriceAndTaxCalculation/ItemTaxDetail" +
                        "&$filter=Date ge datetime'{2}' and Date le datetime'{3}'&$top={0}&$skip={1}",
                        top, skip, tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"), tanggalSampaiString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));
                    string uriTarget = param.uriAPI["CustomerInvoiceNew"] + filter;
					
					Task<HttpResponseMessage> responseTask = client.GetAsync(uriTarget);
					responseTask.Wait();

                    var result = responseTask.Result;

                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    var message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

                    if (jsonEnumerableData.Count == 0)
                    {
                        moreRecords = false;
                        continue;
                    }

                    foreach (JObject data in jsonEnumerableData)
                    {
                        CustInvoice customerinvoice = new CustInvoice();
                        string? ReleaseStatusCode = data.Value<JToken>("ReleaseStatusCode")?.ToString();
                        string? ReleaseStatusCodeText = data.Value<JToken>("ReleaseStatusCodeText")?.ToString();
                        string? CancellationDocumentIndicator = data.Value<JToken>("CancellationDocumentIndicator")?.ToString();
                        List<Dictionary<string, object>>[] itemArray = new List<Dictionary<string, object>>[50000];
                        string? ProcessingTypeCodeText = data.Value<JToken>("ProcessingTypeCodeText").ToString();

                        // True = Bad
                        bool skipEntry = false;
                        skipEntry = !(ProcessingTypeCodeText.Equals("Invoice") && (allowedStatusCode.Contains<string>(ReleaseStatusCode.ToString())));


                        if (skipEntry)
                            continue;
                        string? ObjectID = data.Value<JToken>("ObjectID")?.ToString();
                        DateTime Date = data.Value<DateTime>("Date");
                        string? ID = data.Value<JToken>("ID")?.ToString();
                        string? ReferenceBusinessTransactionDocumentID = data.Value<JToken>("ReferenceBusinessTransactionDocumentID")?.ToString();
                        string? ProcessingTypeCode = data.Value<JToken>("ProcessingTypeCode")?.ToString();
                        string? TypeCode = data.Value<JToken>("TypeCode")?.ToString();
                        string? TypeCodeText = data.Value<JToken>("TypeCodeText")?.ToString();

                        DateTime? DeviatingPostingDate = data.Value<DateTime?>("DeviatingPostingDate") ?? DateTime.MinValue;
                        DateTime? CreationDateTime = data.Value<DateTime?>("CreationDateTime");
                        string? ConsistencyStatusCode = data.Value<JToken>("ConsistencyStatusCode")?.ToString();
                        string? ConsistencyStatusCodeText = data.Value<JToken>("ConsistencyStatusCodeText")?.ToString();

                        string? ApprovalStatusCode = data.Value<JToken>("ApprovalStatusCode")?.ToString();
                        string? ApprovalStatusCodeText = data.Value<JToken>("ApprovalStatusCodeText")?.ToString();
                        decimal? TotalGrossAmount = (decimal?)(data.Value<JToken>("TotalGrossAmount") ?? 0);
                        string? TotalGrossAmountCurrencyCode = data.Value<JToken>("TotalGrossAmountCurrencyCode")?.ToString();
                        string? TotalGrossAmountCurrencyCodeText = data.Value<JToken>("TotalGrossAmountCurrencyCodeText")?.ToString();
                        decimal? TotalNetAmount = (decimal?)(data.Value<JToken>("TotalNetAmount") ?? 0);
                        string? TotalNetAmountCurrencyCode = data.Value<JToken>("TotalNetAmountCurrencyCode")?.ToString();
                        string? TotalNetAmountCurrencyCodeText = data.Value<JToken>("TotalNetAmountCurrencyCodeText")?.ToString();
                        decimal? TotalTaxAmount = (decimal?)(data.Value<JToken>("TotalTaxAmount") ?? 0);
                        string? TotalTaxAmountCurrencyCode = data.Value<JToken>("TotalTaxAmountCurrencyCode")?.ToString();
                        string? TotalTaxAmountCurrencyCodeText = data.Value<JToken>("TotalTaxAmountCurrencyCodeText")?.ToString();
                        string? TextExistsIndicator = data.Value<JToken>("TextExistsIndicator")?.ToString();
                        string? UUID = data.Value<JToken>("UUID")?.ToString();
                        string? LegalID = data.Value<JToken>("LegalID")?.ToString();
                        string? AccountsReceivableDueItemTypeCode = data.Value<JToken>("AccountsReceivableDueItemTypeCode")?.ToString();
                        string? AccountsReceivableDueItemTypeCodeText = data.Value<JToken>("AccountsReceivableDueItemTypeCodeText")?.ToString();
                        DateTime? LastChangeDateTime = data.Value<DateTime?>("LastChangeDateTime") ?? DateTime.MinValue;
                        string? TransferLocationName = data.Value<JToken>("TransferLocationName")?.ToString();
                        string? ClassificationCode = data.Value<JToken>("ClassificationCode")?.ToString();
                        string? ClassificationCodeText = data.Value<JToken>("ClassificationCodeText")?.ToString();
                        string? CurrencyCode = data.Value<JToken>("CurrencyCode")?.ToString();
                        string? CurrencyCodeText = data.Value<JToken>("CurrencyCodeText")?.ToString();

                        DateTime? ChangeDate = data.Value<DateTime?>("LastChangeDateTime");
                        //Get Day,Month,Year
                        int? LastModifiedDate = data.Value<DateTime?>("LastChangeDateTime")?.Day;
                        int? LastModifiedMonth = data.Value<DateTime?>("LastChangeDateTime")?.Month;
                        int? LastModifiedYear = data.Value<DateTime?>("LastChangeDateTime")?.Year;

                        //Payment Control
                        JToken PC = data.Value<JToken>("PaymentControl");
                        string? ObjectID_PaymentControl = PC.Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? ParentObjectID_PaymentControl = PC.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                        string? PaymentReferenceID_PaymentControl = PC.Value<JToken>("PaymentReferenceID")?.ToString() ?? " ";
                        string? PaymentReferenceTypeCode_PaymentControl = PC.Value<JToken>("PaymentReferenceID")?.ToString() ?? " ";
                        string? PaymentReferenceTypeCodeText_PaymentControl = PC.Value<JToken>("PaymentReferenceTypeCodeText")?.ToString() ?? " ";
                        string? PaymentFormCode_PaymentControl = PC.Value<JToken>("PaymentFormCode")?.ToString() ?? " ";
                        string? PaymentFormCodeText_PaymentControl = PC.Value<JToken>("PaymentFormCodeText")?.ToString() ?? " ";

                        //Buyer Party
                        JToken BP = data.Value<JToken>("BuyerParty");
                        string? ObjectID_BuyerParty = BP.Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? ParentObjectID_BuyerParty = BP.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                        string? PartyID_BuyerParty = BP.Value<JToken>("PartyID")?.ToString() ?? " ";
                        JToken BPName = BP.Value<JToken>("BuyerPartyName");
                        string? ObjectID_BPName = BPName.FirstOrDefault().Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? FormattedName_BPName = BPName.FirstOrDefault().Value<JToken>("FormattedName")?.ToString() ?? " ";
                        JToken BPFormatAddress = BP.Value<JToken>("BuyerPartyFormattedAddress");
                        string? ObjectID_BPFormattedAddress = BPFormatAddress.FirstOrDefault().Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? FormattedPostalAddressDescription_BPFormattedAddress = BPFormatAddress.FirstOrDefault().Value<JToken>("FormattedPostalAddressDescription")?.ToString() ?? " ";

                        //Involved Party
                        JToken IP = data.Value<JToken>("InvolvedParty");
                        string[] ObjectID_IP = new string[5];
                        string[] ParentObjectID_IP = new string[5];
                        string[] PartyID_IP = new string[5];
                        string[] PartyTypeCode_IP = new string[5];
                        string[] PartyTypeCodeText_IP = new string[5];
                        string[] RoleCode_IP = new string[5];
                        string[] RoleCodeText_IP = new string[5];
                        string[] ObjectID_IPName = new string[5];
                        string[] FormattedName_IPName = new string[5];
                        string[] ObjectID_IPAddress = new string[5];
                        string[] FormattedPostalAddressDescription_IPAddress = new string[5];
                        int i = 0;
                        foreach (JObject data2 in IP)
                        {
                            ObjectID_IP[i] = data2.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            ParentObjectID_IP[i] = data2.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            PartyID_IP[i] = data2.Value<JToken>("PartyID")?.ToString() ?? " ";
                            PartyTypeCode_IP[i] = data2.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                            PartyTypeCodeText_IP[i] = data2.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";
                            RoleCode_IP[i] = data2.Value<JToken>("RoleCode")?.ToString() ?? " ";
                            RoleCodeText_IP[i] = data2.Value<JToken>("RoleCodeText")?.ToString() ?? " ";
                            JToken IPName = data2.Value<JToken>("InvolvedPartyDisplayName");
                            ObjectID_IPAddress[i] = IPName?.First().Value<JToken>("ObjectID").ToString() ?? " ";
                            FormattedName_IPName[i] = IPName?.First().Value<JToken>("FormattedName").ToString() ?? " ";
                            JToken IPFormattedAddress = data2.Value<JToken>("InvolvedPartyFormattedAddress");
                            ObjectID_IPAddress[i] = IPFormattedAddress?.First().Value<JToken>("ObjectID")?.ToString() ?? " ";
                            FormattedPostalAddressDescription_IPAddress[i] = IPFormattedAddress?.First().Value<JToken>("FormattedPostalAddressDescription")?.ToString() ?? " ";
                            i += 1;
                        }

                        //Cash Discount Term
                        JToken CDT = data.Value<JToken>("CashDiscountTerms");
                        string? ObjectID_CDT = " ";
                        string? ParentObjectID_CDT = " ";
                        string? PaymentTermsCode_CDT = " ";
                        string? PaymentTermsCodeText_CDT = "Immediately";
                        DateTime? FullPaymentEndDate_CDT = DateTime.MinValue;
                        DateTime? PaymentBaselineDate_CDT = DateTime.MinValue;
                        if (CDT.Count() > 1)
                        {
                            ObjectID_CDT = CDT.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            ParentObjectID_CDT = CDT.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            PaymentTermsCode_CDT = CDT.Value<JToken>("PaymentTermsCode")?.ToString() ?? " ";
                            PaymentTermsCodeText_CDT = CDT.Value<JToken>("PaymentTermsCodeText")?.ToString() ?? "Immediately";
                            if (PaymentTermsCodeText_CDT.Length == 0)
                            {
                                PaymentTermsCodeText_CDT = "Immediately";
                            }
                            FullPaymentEndDate_CDT = CDT.Value<DateTime?>("FullPaymentEndDate") ?? DateTime.MinValue;
                            PaymentBaselineDate_CDT = CDT.Value<DateTime?>("PaymentBaselineDate") ?? DateTime.MinValue;
                        }

                        //Price and Tax Calculation
                        JToken PATC = data.Value<JToken>("PriceAndTaxCalculation");
                        string? ObjectID_PATC = " ";
                        string? ParentObjectID_PATC = " ";
                        string? CurrencyCode_PATC = " ";
                        string? CurrencyCodeText_PATC = " ";
                        string? PricingProcedureCode_PATC = " ";
                        string? PricingProcedureCodeText_PATC = " ";
                        if (PATC.Count() > 1)
                        {
                            ObjectID_PATC = PATC.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            ParentObjectID_PATC = PATC.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            CurrencyCode_PATC = PATC.Value<JToken>("CurrencyCode")?.ToString() ?? " ";
                            CurrencyCodeText_PATC = PATC.Value<JToken>("CurrencyCodeText")?.ToString() ?? " ";
                            PricingProcedureCode_PATC = PATC.Value<JToken>("PricingProcedureCode")?.ToString() ?? " ";
                            PricingProcedureCodeText_PATC = PATC.Value<JToken>("PricingProcedureCodeText")?.ToString() ?? " ";
                        }


                        int n = 0;

                        JToken Item = data.Value<JToken>("Item");
                        foreach (JObject data3 in Item)
                        {
                            List<Dictionary<string, object>> itemsData = new List<Dictionary<string, object>>();

                            JToken meta = data3.Value<JToken>("__metadata");

                            var itemData = new Dictionary<string, object>
                            {
                                { "Type", meta.Value<JToken>("type")?.ToString() ?? " " },
                                { "ObjectID_Item", data3.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                { "ParentObjectID_Item", data3.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                { "ID_Item", data3.Value<JToken>("ID")?.ToString() ?? " " },
                                { "InvID_Item", data.Value<JToken>("ID")?.ToString() ?? " "},
                                { "ProcessingTypeCode_Item", data3.Value<JToken>("ProcessingTypeCode")?.ToString() ?? " " },
                                { "ProcessingTypeCodeText_Item", data3.Value<JToken>("ProcessingTypeCodeText")?.ToString() ?? " " },
                                { "ProductID_Item", data3.Value<JToken>("ProductID")?.ToString() ?? " " },
                                { "ProductTypeCode_Item", data3.Value<JToken>("ProductTypeCode")?.ToString() ?? " " },
                                { "ProductTypeCodeText_Item", data3.Value<JToken>("ProductTypeCodeText")?.ToString() ?? " " },
                                { "CashDiscountDeductibleIndicator_Item", data3.Value<JToken>("CashDiscountDeductibleIndicator")?.ToString() ?? " " },
                                { "Description_Item", data3.Value<JToken>("Description")?.ToString() ?? " " },
                                { "Quantity_Item", (decimal?)(data3.Value<JToken>("Quantity") ?? 0) },
                                { "QuantityUnitCode_Item", data3.Value<JToken>("QuantityUnitCode")?.ToString() ?? " " },
                                { "QuantityUnitCodeText_Item", data3.Value<JToken>("QuantityUnitCodeText")?.ToString() ?? " " },
                                { "GrossAmount_Item", (decimal?)(data3.Value<JToken>("GrossAmount") ?? 0) },
                                { "GrossAmountCurrencyCode_Item", data3.Value<JToken>("GrossAmountCurrencyCode")?.ToString() ?? " " },
                                { "GrossAmountCurrencyCodeText_Item", data3.Value<JToken>("GrossAmountCurrencyCodeText")?.ToString() ?? " " },
                                { "NetAmount_Item", (decimal?)(data3.Value<JToken>("NetAmount") ?? 0) },
                                { "NetAmountCurrencyCode_Item", data3.Value<JToken>("NetAmountCurrencyCode")?.ToString() ?? " " },
                                { "NetAmountCurrencyCodeText_Item", data3.Value<JToken>("NetAmountCurrencyCodeText")?.ToString() ?? " " },
                                { "TaxAmount_Item", (decimal?)(data3.Value<JToken>("TaxAmount") ?? 0) },
                                { "TaxAmountCurrencyCode_Item", data3.Value<JToken>("TaxAmountCurrencyCode")?.ToString() ?? " " },
                                { "TaxAmountCurrencyCodeText_Item", data3.Value<JToken>("TaxAmountCurrencyCodeText")?.ToString() ?? " " },
                                { "ProvisionStartDate_Item", data3.Value<DateTime?>("ProvisionStartDate") ?? DateTime.MinValue },
                                { "ProvisionDate_Item", data3.Value<DateTime?>("ProvisionDate") ?? DateTime.MinValue },
                                { "SalesOrganisationID_Item", data3.Value<JToken>("SalesOrganisationID")?.ToString() ?? " " },
                                { "DistributionChannelCode_Item", data3.Value<JToken>("DistributionChannelCode")?.ToString() ?? " " },
                                { "DistributionChannelCodeText_Item", data3.Value<JToken>("DistributionChannelCodeText")?.ToString() ?? " " },
                                { "SalesOrganisationUUID_Item", data3.Value<JToken>("SalesOrganisationUUID")?.ToString() ?? " " },
                                { "PartyID_Item", data3.Value<JToken>("PartyID")?.ToString() ?? " " },
                                { "PartyUUID_Item", data3.Value<JToken>("PartyUUID")?.ToString() ?? " " },
                                { "RoleCategoryCode_Item", data3.Value<JToken>("RoleCategoryCode")?.ToString() ?? " " },
                                { "RoleCategoryCodeText_Item", data3.Value<JToken>("RoleCategoryCodeText")?.ToString() ?? " " },
                                { "RoleCode_Item", data3.Value<JToken>("RoleCode")?.ToString() ?? " " },
                                { "RoleCodeText_Item", data3.Value<JToken>("RoleCodeText")?.ToString() ?? " " },
                                { "PartyID1_Item", data3.Value<JToken>("PartyID1")?.ToString() ?? " " },
                                { "PartyUUID1_Item", data3.Value<JToken>("PartyUUID1")?.ToString() ?? " " },
                                { "RoleCategoryCode1Text_Item", data3.Value<JToken>("RoleCategoryCode1Text")?.ToString() ?? " " },
                                { "RoleCode1_Item", data3.Value<JToken>("RoleCode1")?.ToString() ?? " " },
                                { "RoleCode1Text_Item", data3.Value<JToken>("RoleCode1Text")?.ToString() ?? " " }
                            };
                            itemsData.Add(itemData);

                            JToken IPTC = data3.Value<JToken>("ItemPriceAndTaxCalculation");
                            JToken IPTC_Meta = IPTC.Value<JToken>("__metadata");
                            var itemData2 = new Dictionary<string, object>
                            {
                                { "Type", IPTC_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                { "ObjectID_Item", IPTC.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                { "ParentObjectID_Item", IPTC.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                { "CountryCode_Item", IPTC.Value<JToken>("CountryCode")?.ToString() ?? " " },
                                { "CountryCodeText_Item", IPTC.Value<JToken>("CountryCodeText")?.ToString() ?? " " },
                                { "TaxJurisdictionCode_Item", IPTC.Value<JToken>("TaxJurisdictionCode")?.ToString() ?? " " },
                                { "TaxJurisdictionCodeText_Item", IPTC.Value<JToken>("TaxJurisdictionCodeText")?.ToString() ?? " " },
                                { "RegisterDateTime_Item", IPTC.Value<DateTime?>("RegisterDateTime") ?? DateTime.MinValue },
                                { "TaxationCharacteristicsCode_Item", IPTC.Value<JToken>("TaxationCharacteristicsCode")?.ToString() ?? " " },
                                { "TaxationCharacteristicsCodeText_Item", IPTC.Value<JToken>("TaxationCharacteristicsCodeText")?.ToString() ?? " " },
                                { "WithholdingTaxationCharacteristicsCode_Item", IPTC.Value<JToken>("WithholdingTaxationCharacteristicsCode")?.ToString() ?? " " },
                                { "WithholdingTaxationCharacteristicsCodeText_Item", IPTC.Value<JToken>("WithholdingTaxationCharacteristicsCodeText")?.ToString() ?? " " },
                            };
                            itemsData.Add(itemData2);

                            JToken TD = IPTC.Value<JToken>("ItemTaxDetail");
                            JToken TD_Meta = TD.First().Value<JToken>("__metadata");
                            var itemDataTax = new Dictionary<string, object>
                            {
                                { "Type",TD_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                { "ObjectID", TD.FirstOrDefault().Value<JToken>("ObjectID")?.ToString() ?? " " },
                                { "ParentObjectID", TD.FirstOrDefault().Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                { "TypeCode", TD.FirstOrDefault().Value<JToken>("TypeCode")?.ToString() ?? " " },
                                { "TypeCodeText", TD.FirstOrDefault().Value<JToken>("TypeCodeText")?.ToString() ?? " " },
                                { "RateTypeCode", TD.FirstOrDefault().Value<JToken>("RateTypeCode")?.ToString() ?? " " },
                                { "RateTypeCodeText", TD.FirstOrDefault().Value<JToken>("RateTypeCodeText")?.ToString() ?? " " }
                            };
                            itemsData.Add(itemDataTax);

                            JToken Reference = data3.Value<JToken>("ItemBusinessTransactionDocumentReference");
                            string OutBoundDelivID = " ";
                            string SalesOrderID = " ";
                            string error = "";
                            foreach (JObject data4 in Reference)
                            {
                                string typecode = data4.Value<JToken>("TypeCode")?.ToString();
                                //Get ID for Purchase Order ID
                                // if (typecode != "001")
                                // continue;

                                foreach (JObject data5 in Reference)
                                {
                                    if (data5.Value<JToken>("TypeCode")?.ToString() == "73") {
                                        OutBoundDelivID = data5.Value<JToken>("ID")?.ToString() ?? "Empty";
                                    }
                                    if (data5.Value<JToken>("TypeCode")?.ToString() == "114")
                                    {
                                        SalesOrderID = data5.Value<JToken>("ID")?.ToString() ?? "Empty";
                                    }
                                }

                                JToken Reference_Meta = data4.Value<JToken>("__metadata");
                                var itemData3 = new Dictionary<string, object>
                                {
                                    { "Type", Reference_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                    { "ObjectID", data4.Value<JToken>("ObjectUD")?.ToString() ?? " " },
                                    { "ParentObjectID", data4.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                    { "RelationshipRoleCode", data4.Value<JToken>("RelationshipRoleCode")?.ToString() ?? " " },
                                    { "RelationshipRoleCodeText", data4.Value<JToken>("RelationshipRoleCodeText")?.ToString() ?? " " },
                                    { "ID", data4.Value<JToken>("ID")?.ToString() ?? " " },
                                    { "OutboundDeliveryID", OutBoundDelivID},
                                    { "SalesOrderID", SalesOrderID },
                                    { "ItemID", data4.Value<JToken>("ItemID")?.ToString() ?? " " },
                                    { "ItemTypeCode", data4.Value<JToken>("ItemTypeCode")?.ToString() ?? " " },
                                    { "ItemTypeCodeText", data4.Value<JToken>("ItemTypeCodeText")?.ToString() ?? " " },
                                    { "TypeCode", data4.Value<JToken>("TypeCode")?.ToString() ?? " " },
                                    { "TypeCodeText", data4.Value<JToken>("TypeCodeText")?.ToString() ?? " " },
                                };
                                if (itemData3 == null)
                                {
                                    error = "HIT";
                                }
                                itemsData.Add(itemData3);
                            }

                            JToken MP = IPTC.Value<JToken>("ItemMainPrice");
                            JToken MP_Meta = MP.Value<JToken>("__metadata");
                            var itemData4 = new Dictionary<string, object>
                            {
                                { "Type", MP_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                { "ObjectID", MP.Value<JToken>("ObjectUD")?.ToString() ?? " " },
                                { "ParentObjectID", MP.Value<JToken>("ParentObjectUD")?.ToString() ?? " " },
                                { "CalculatedAmount", (decimal?)(MP.Value<JToken>("CalculatedAmount") ?? 0 )},
                                { "CurrencyCode", MP.Value<JToken>("CurrencyCode")?.ToString() ?? " " },
                                { "CurrencyCodeText", MP.Value<JToken>("CurrencyCodeText")?.ToString() ?? " " },
                                { "Amount", (decimal?)(MP.Value<JToken>("Amount") ?? 0 )},
                                { "CurrencyCode1", MP.Value<JToken>("CurrencyCode1")?.ToString() ?? " " },
                                { "CurrencyCodeText1", MP.Value<JToken>("CurrencyCodeText1")?.ToString() ?? " " },
                                { "Quantity", (decimal?)(MP.Value<JToken>("Quantity") ?? 0 )},
                                { "unitCode", MP.Value<JToken>("unitCode")?.ToString() ?? " " },
                                { "unitCodeText", MP.Value<JToken>("unitCodeText")?.ToString() ?? " " },
                                { "Description", MP.Value<JToken>("Description")?.ToString() ?? " " },
                                { "EffectiveIndicator", MP.Value<JToken>("EffectiveIndicator")?.ToString() ?? " " },
                                { "InactivityReasonCode", MP.Value<JToken>("InactivityReasonCode")?.ToString() ?? " " },
                                { "InactivityReasonCodeText", MP.Value<JToken>("InactivityReasonCodeText")?.ToString() ?? " " },
                                { "ManuallyChangedIndicator", MP.Value<JToken>("ManuallyChangedIndicator")?.ToString() ?? " " },
                                { "BaseDecimalValue", (decimal?)(MP.Value<JToken>("BaseDecimalValue") ?? 0 )},
                                { "BaseMeasureUnitCode", MP.Value<JToken>("BaseMeasureUnitCode")?.ToString() ?? " " },
                                { "BaseMeasureUnitCodeText", MP.Value<JToken>("BaseMeasureUnitCodeText")?.ToString() ?? " " },
                                { "DecimalValue", (decimal?)(MP.Value<JToken>("DecimalValue") ?? 0 )},
                                { "TypeCode", MP.Value<JToken>("TypeCode")?.ToString() ?? " " },
                                { "TypeCodeText", MP.Value<JToken>("TypeCodeText")?.ToString() ?? " " }
                            };

                            itemsData.Add(itemData4);

                            JToken IText = data3.Value<JToken>("ItemText");
                            if (IText.Count() > 0)
                            {
                                foreach (JObject itext in IText)
                                {
                                    string? ItemText_TypeCode = itext.Value<JToken>("TypeCode")?.ToString() ?? " ";
                                    if (ItemText_TypeCode != "10024")
                                        continue;
                                    JToken IText_Meta = itext.Value<JToken>("__metadata");
                                    var itemData5 = new Dictionary<string, object>
                                    {
                                        { "Type", IText_Meta.Value<JToken>("type")?.ToString() ?? " " },
                                        { "ObjectID", itext.Value<JToken>("ObjectID")?.ToString() ?? " "},
                                        { "ParentObjectID", itext.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                        { "Text", itext.Value<JToken>("Text")?.ToString() ?? " " },
                                        { "LanguageCode", itext.Value<JToken>("LanguageCode")?.ToString() ?? " " },
                                        { "LanguageCodeText", itext.Value<JToken>("LanguageCodeText")?.ToString() ?? " " },
                                        { "TypeCode", itext.Value<JToken>("TypeCode")?.ToString() ?? " " },
                                        { "TypeCodeText", itext.Value<JToken>("TypeCodeText")?.ToString() ?? " " },
                                        { "AuthorUUID", itext.Value<JToken>("AuthorUUID")?.ToString() ?? " " },
                                        { "AuthorName", itext.Value<JToken>("AuthorName")?.ToString() ?? " " },
                                        { "CreatedOn", (DateTime?)itext.Value<DateTime?>("CreatedOn") ?? DateTime.MinValue },
                                        { "CreatedBy", itext.Value<JToken>("CreatedBy")?.ToString() ?? " " },
                                        { "UpdatedOn", (DateTime?)itext.Value<DateTime?>("UpdatedOn") ?? DateTime.MinValue },
                                        { "LastUpdatedBy", itext.Value<JToken>("LastUpdatedBy")?.ToString() ?? " " },
                                        { "FormattedText", itext.Value<JToken>("FormattedText")?.ToString() ?? " " }
                                    };
                                    itemsData.Add(itemData5);
                                }
                            }

                            itemArray[n] = itemsData;
                            n++;
                        }
                        Dictionary<string, object>? secondItemData = null;
                        Dictionary<string, object>? thirdItemData = null;
                        Dictionary<string, object>? fourthItemData = null;

                        //Bill From Party
                        JToken BFP = data.Value<JToken>("BillFromParty");
                        string? ObjectID_BFP = BFP.Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? ParentObjectID_BFP = BFP.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                        string? PartyTypeCode_BFP = BFP.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                        string? PartyTypeCodeText_BFP = BFP.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";
                        string? PartyID_BFP = BFP.Value<JToken>("PartyID")?.ToString() ?? " ";
                        string? PartyUUID_BFP = BFP.Value<JToken>("PartyUUID")?.ToString() ?? " ";
                        string? RoleCategoryCode_BFP = BFP.Value<JToken>("RoleCategoryCode")?.ToString() ?? " ";
                        string? RoleCategoryCodeText_BFP = BFP.Value<JToken>("RoleCategoryCodeText")?.ToString() ?? " ";
                        string? RoleCode_BFP = BFP.Value<JToken>("RoleCode")?.ToString() ?? " ";
                        string? RoleCodeText_BFP = BFP.Value<JToken>("RoleCodeText")?.ToString() ?? " ";
                        string? AddressHostTypeCode_BFP = BFP.Value<JToken>("AddressHostTypeCode")?.ToString() ?? " ";
                        string? AddressHostTypeCodeText_BFP = BFP.Value<JToken>("AddressHostTypeCodeText")?.ToString() ?? " ";
                        string? AddressHostUUID_BFP = BFP.Value<JToken>("AddressHostUUID")?.ToString() ?? " ";

                        //Bill To Party
                        JToken BTP = data.Value<JToken>("BillToParty");
                        string? ObjectID_BTP = BTP.Value<JToken>("ObjectID")?.ToString() ?? " ";
                        string? ParentObjectID_BTP = BTP.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                        string? PartyUUID_BTP = BTP.Value<JToken>("PartyUUID")?.ToString() ?? " ";
                        string? RoleCategoryCode_BTP = BTP.Value<JToken>("RoleCategoryCode")?.ToString() ?? " ";
                        string? RoleCategoryCodeText_BTP = BTP.Value<JToken>("RoleCategoryCodeText")?.ToString() ?? " ";
                        string? RoleCode_BTP = BTP.Value<JToken>("RoleCode")?.ToString() ?? " ";
                        string? RoleCodeText_BTP = BTP.Value<JToken>("RoleCodeText")?.ToString() ?? " ";
                        string? PartyTypeCode_BTP = BTP.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                        string? PartyTypeCodeText_BTP = BTP.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";
                        string? PartyID_BTP = BTP.Value<JToken>("PartyID")?.ToString() ?? " ";
                        string? AddressHostUUID_BTP = BTP.Value<JToken>("AddressHostUUID")?.ToString() ?? " ";
                        string? AddressHostTypeCode_BTP = BTP.Value<JToken>("AddressHostTypeCode")?.ToString() ?? " ";
                        string? AddressHostTypeCodeText_BTP = BTP.Value<JToken>("AddressHostTypeCodeText")?.ToString() ?? " ";

                        JToken text = data.Value<JToken>("TextContent");
                        string? Text_TypeCode = " ";
                        string? Text_ObjectID = " ";
                        string? Text_ParentObjectID = " ";
                        string? Text_Content = " ";
                        string? Text_TypeCodeText = " ";
                        if (text.Count() > 0)
                        {
                            foreach (JObject text2 in text)
                            {
                                Text_TypeCode = text2.Value<JToken>("TypeCode")?.ToString() ?? " ";
                                if (Text_TypeCode != "10024")
                                    continue;
                                Text_ObjectID = text2.Value<JToken>("ObjectID")?.ToString() ?? " ";
                                Text_ParentObjectID = text2.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                                Text_Content = text2.Value<JToken>("Text")?.ToString() ?? " ";
                                Text_TypeCodeText = text2.Value<JToken>("TypeCodeText")?.ToString() ?? " ";
                            }
                        }

                        // Fetch Rate
                        decimal? exchangeRate = 0;
                        DateTime? exchangeDate = DateTime.MinValue;

                        // Get exchange rate
                        using (HttpClient clientRate = new HttpClient()) {
                            clientRate.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                            string uriRateTarget = String.Format(param.uriAPI["ExchangeRate"], ID);

                            var responseRateTask = clientRate.GetAsync(uriRateTarget);
                            responseRateTask.Wait();

                            var resultRate = responseRateTask.Result;

                            if (resultRate.IsSuccessStatusCode)
                            {
                                var messageRate = resultRate.Content.ReadAsStringAsync();
                                messageRate.Wait();

                                string jsonRawRate = messageRate.Result;
                                JObject jsonResponseRate = JObject.Parse(jsonRawRate);
                                JArray jsonRateEnumerableData = (JArray)jsonResponseRate["d"]["results"];

                                if (jsonRateEnumerableData.Count > 0) {
                                    exchangeRate = jsonRateEnumerableData[0].Value<decimal?>("Rate") ?? 0;
                                    exchangeDate = jsonRateEnumerableData[0].Value<DateTime?>("CurrencyConversionDate");
                                }
                            }

                        }

                        var existingInvoice = taxcontext.CustInvoice.SingleOrDefault(c => c.ObjectID == ObjectID);
                        //var existingInvoiceItem = taxcontext.CustInvoiceItem.SingleOrDefault(c => c.Item_InvID == ID);

                        int CurrentDay = CurrentDate.Day;
                        int CurrentMonth = CurrentDate.Month;
                        int CurrentYear = CurrentDate.Year;


                        var UpdateFlag = 0;
                        var m = 0;
                        if ((LastModifiedDate == CurrentDay && LastModifiedMonth == CurrentMonth && LastModifiedYear == CurrentYear) || (ReleaseStatusCode.Equals("4") || ReleaseStatusCode.Equals("5"))) {
                            UpdateFlag = 1;
                        };

                        if (existingInvoice != null)
                        {
                            if (UpdateFlag == 1)
                            {
                                existingInvoice.exchangeRate = exchangeRate;
                                existingInvoice.exchangeDate = exchangeDate;
                                existingInvoice.ObjectID = ObjectID;
                                existingInvoice.Date = Date;
                                existingInvoice.InvID = ID;
                                existingInvoice.ReferenceBusinessTransactionDocumentID = ReferenceBusinessTransactionDocumentID;
                                existingInvoice.ProcessingTypeCode = ProcessingTypeCode;
                                existingInvoice.ProcessingTypeCodeText = ProcessingTypeCodeText;
                                existingInvoice.ReleaseStatusCode = ReleaseStatusCode;
                                existingInvoice.ReleaseStatusCodeText = ReleaseStatusCodeText;

                                // Be CI -> Customer Invoice in Processing TypeCode
                                if (!existingInvoice.ProcessingTypeCode.Equals("CI") || !existingInvoice.ReleaseStatusCode.Equals("3") || !(ReleaseStatusCode.Equals("4") || !(ReleaseStatusCode.Equals("5"))))
                                {
                                    continue;

                                }
                                existingInvoice.TypeCode = TypeCode;
                                existingInvoice.TypeCodeText = TypeCodeText;
                                existingInvoice.CancellationDocumentIndicator = CancellationDocumentIndicator;
                                existingInvoice.DeviatingPostingDate = DeviatingPostingDate;
                                existingInvoice.CreationDateTime = CreationDateTime;
                                existingInvoice.ConsistencyStatusCode = ConsistencyStatusCode;
                                existingInvoice.ConsistencyStatusCodeText = ConsistencyStatusCodeText;

                                existingInvoice.ApprovalStatusCode = ApprovalStatusCode;
                                existingInvoice.ApprovalStatusCodeText = ApprovalStatusCodeText;
                                existingInvoice.TotalGrossAmount = TotalGrossAmount;
                                existingInvoice.TotalGrossAmountCurrencyCode = TotalGrossAmountCurrencyCode;
                                existingInvoice.TotalGrossAmountCurrencyCodeText = TotalGrossAmountCurrencyCodeText;
                                existingInvoice.TotalNetAmount = TotalNetAmount;
                                existingInvoice.TotalNetAmountCurrencyCode = TotalNetAmountCurrencyCode;
                                existingInvoice.TotalNetAmountCurrencyCodeText = TotalNetAmountCurrencyCodeText;
                                existingInvoice.TotalTaxAmount = TotalTaxAmount;
                                existingInvoice.TotalTaxAmountCurrencyCode = TotalTaxAmountCurrencyCode;
                                existingInvoice.TotalTaxAmountCurrencyCodeText = TotalTaxAmountCurrencyCodeText;
                                existingInvoice.TextExistsIndicator = TextExistsIndicator;
                                existingInvoice.UUID = UUID;
                                existingInvoice.LegalID = LegalID;
                                existingInvoice.AccountsReceivableDueItemTypeCode = AccountsReceivableDueItemTypeCode;
                                existingInvoice.AccountsReceivableDueItemTypeCodeText = AccountsReceivableDueItemTypeCodeText;
                                existingInvoice.LastChangeDateTime = LastChangeDateTime;
                                existingInvoice.TransferLocationName = TransferLocationName;
                                existingInvoice.ClassificationCode = ClassificationCode;
                                existingInvoice.ClassificationCodeText = ClassificationCodeText;
                                existingInvoice.CurrencyCode = CurrencyCode;
                                existingInvoice.CurrencyCodeText = CurrencyCodeText;
                                existingInvoice.LastChangeDateTime = LastChangeDateTime;
                                existingInvoice.pc_ObjectID = ObjectID_PaymentControl;
                                existingInvoice.pc_ParentObjectID = ParentObjectID_PaymentControl;
                                existingInvoice.pc_PaymentReferenceID = PaymentReferenceID_PaymentControl;
                                existingInvoice.pc_PaymentReferenceTypeCode = PaymentReferenceTypeCode_PaymentControl;
                                existingInvoice.pc_PaymentReferenceTypeCodeText = PaymentReferenceTypeCodeText_PaymentControl;
                                existingInvoice.pc_PaymentFormCode = PaymentFormCode_PaymentControl;
                                existingInvoice.pc_PaymentFormCodeText = PaymentFormCodeText_PaymentControl;
                                existingInvoice.bp_ObjectID = ObjectID_BuyerParty;
                                existingInvoice.bp_ParentObjectID = ParentObjectID_BuyerParty;
                                existingInvoice.bp_PartyID = PartyID_BuyerParty;
                                existingInvoice.bp_FormattedName = FormattedName_BPName;
                                existingInvoice.bp_FormattedPostalAddressDescription = FormattedPostalAddressDescription_BPFormattedAddress;
                                //IP 1
                                existingInvoice.ip_ObjectID = ObjectID_IP[0];
                                existingInvoice.ip_ParentObjectID = ParentObjectID_IP[0];
                                existingInvoice.ip_PartyID = PartyID_IP[0];
                                existingInvoice.ip_PartyTypeCode = PartyTypeCode_IP[0];
                                existingInvoice.ip_PartyTypeCodeText = PartyTypeCodeText_IP[0];
                                existingInvoice.ip_RoleCode = RoleCode_IP[0];
                                existingInvoice.ip_RoleCodeText = RoleCodeText_IP[0];
                                existingInvoice.ip_FormattedName = FormattedName_IPName[0];
                                existingInvoice.ip_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[0];
                                //IP 2
                                if (ObjectID_IP[1] != null)
                                {
                                    existingInvoice.ip2_ObjectID = ObjectID_IP[1];
                                    existingInvoice.ip2_ParentObjectID = ParentObjectID_IP[1];
                                    existingInvoice.ip2_PartyID = PartyID_IP[1];
                                    existingInvoice.ip2_PartyTypeCode = PartyTypeCode_IP[1];
                                    existingInvoice.ip2_PartyTypeCodeText = PartyTypeCodeText_IP[1];
                                    existingInvoice.ip2_RoleCode = RoleCode_IP[1];
                                    existingInvoice.ip2_RoleCodeText = RoleCodeText_IP[1];
                                    existingInvoice.ip2_FormattedName = FormattedName_IPName[1];
                                    existingInvoice.ip2_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[1];
                                }
                                //IP 3
                                if (ObjectID_IP[2] != null)
                                {
                                    existingInvoice.ip3_ObjectID = ObjectID_IP[2];
                                    existingInvoice.ip3_ParentObjectID = ParentObjectID_IP[2];
                                    existingInvoice.ip3_PartyID = PartyID_IP[2];
                                    existingInvoice.ip3_PartyTypeCode = PartyTypeCode_IP[2];
                                    existingInvoice.ip3_PartyTypeCodeText = PartyTypeCodeText_IP[2];
                                    existingInvoice.ip3_RoleCode = RoleCode_IP[2];
                                    existingInvoice.ip3_RoleCodeText = RoleCodeText_IP[2];
                                    existingInvoice.ip3_FormattedName = FormattedName_IPName[2];
                                    existingInvoice.ip3_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[2];
                                }
                                //IP 4
                                if (ObjectID_IP[3] != null)
                                {
                                    existingInvoice.ip4_ObjectID = ObjectID_IP[3];
                                    existingInvoice.ip4_ParentObjectID = ParentObjectID_IP[3];
                                    existingInvoice.ip4_PartyID = PartyID_IP[3];
                                    existingInvoice.ip4_PartyTypeCode = PartyTypeCode_IP[3];
                                    existingInvoice.ip4_PartyTypeCodeText = PartyTypeCodeText_IP[3];
                                    existingInvoice.ip4_RoleCode = RoleCode_IP[3];
                                    existingInvoice.ip4_RoleCodeText = RoleCodeText_IP[3];
                                    existingInvoice.ip4_FormattedName = FormattedName_IPName[3];
                                    existingInvoice.ip4_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[3];
                                }
                                existingInvoice.cdt_ObjectID = ObjectID_CDT;
                                existingInvoice.cdt_ParentObjectID = ParentObjectID_CDT;
                                existingInvoice.cdt_PaymentTermsCode = PaymentTermsCode_CDT;
                                existingInvoice.cdt_PaymentTermsCodeText = PaymentTermsCodeText_CDT;
                                existingInvoice.cdt_FullPaymentEndDate = FullPaymentEndDate_CDT;
                                existingInvoice.cdt_PaymentBaselineDate = PaymentBaselineDate_CDT;
                                existingInvoice.patc_ObjectID = ObjectID_PATC;
                                existingInvoice.patc_ParentObjectID = ParentObjectID_PATC;
                                existingInvoice.patc_CurrencyCode = CurrencyCode_PATC;
                                existingInvoice.patc_CurrencyCodeText = CurrencyCodeText_PATC;
                                existingInvoice.patc_PricingProcedureCode = PricingProcedureCode_PATC;
                                existingInvoice.patc_PricingProcedureCodeText = PricingProcedureCodeText_PATC;
                                existingInvoice.bfp_ObjectID = ObjectID_BFP;
                                existingInvoice.bfp_ParentObjectID = ParentObjectID_BFP;
                                existingInvoice.bfp_PartyTypeCode = PartyTypeCode_BFP;
                                existingInvoice.bfp_PartyTypeCodeText = PartyTypeCodeText_BFP;
                                existingInvoice.bfp_PartyID = PartyID_BFP;
                                existingInvoice.bfp_PartyUUID = PartyUUID_BFP;
                                existingInvoice.bfp_RoleCategoryCode = RoleCategoryCode_BFP;
                                existingInvoice.bfp_RoleCategoryCodeText = RoleCategoryCodeText_BFP;
                                existingInvoice.bfp_RoleCode = RoleCode_BFP;
                                existingInvoice.bfp_RoleCodeText = RoleCodeText_BFP;
                                existingInvoice.bfp_AddressHostTypeCode = AddressHostTypeCode_BFP;
                                existingInvoice.bfp_AddressHostTypeCodeText = AddressHostTypeCodeText_BFP;
                                existingInvoice.bfp_AddressHostUUID = AddressHostUUID_BFP;
                                existingInvoice.btp_ObjectID = ObjectID_BTP;
                                existingInvoice.btp_ParentObjectID = ParentObjectID_BTP;
                                existingInvoice.btp_PartyUUID = PartyID_BTP;
                                existingInvoice.btp_RoleCategoryCode = RoleCategoryCode_BTP;
                                existingInvoice.btp_RoleCategoryCodeText = RoleCategoryCodeText_BTP;
                                existingInvoice.btp_RoleCode = RoleCode_BTP;
                                existingInvoice.btp_RoleCodeText = RoleCodeText_BTP;
                                existingInvoice.btp_PartyTypeCode = PartyTypeCode_BTP;
                                existingInvoice.btp_PartyTypeCodeText = PartyTypeCodeText_BTP;
                                existingInvoice.btp_PartyID = PartyID_BTP;
                                existingInvoice.btp_AddressHostUUID = AddressHostUUID_BTP;
                                existingInvoice.btp_AddressHostTypeCode = AddressHostTypeCode_BTP;
                                existingInvoice.btp_AddressHostTypeCodeText = AddressHostTypeCodeText_BTP;
                                existingInvoice.text_ObjectID = Text_ObjectID;
                                existingInvoice.text_ParentObjectID = Text_ParentObjectID;
                                existingInvoice.text_Content = Text_Content;
                                existingInvoice.text_TypeCode = Text_TypeCode;
                                existingInvoice.text_TypeCodeText = Text_TypeCodeText;
                                foreach (var item in itemArray)
                                {
                                    if (item == null)
                                    {
                                        break;
                                    }

                                    var GeneralItem = new Dictionary<string, object>();
                                    var Calculation = new Dictionary<string, object>();
                                    var Reference = new Dictionary<string, object>();
                                    var MainPrice = new Dictionary<string, object>();
                                    var Tax = new Dictionary<string, object>();
                                    var Text = new Dictionary<string, object>();

                                    foreach (var entry in item)
                                    {
                                        if (entry["Type"].Equals("cust.Item"))
                                        {
                                            GeneralItem = entry;
                                            continue;
                                        }

                                        if (entry["Type"].Equals("cust.ItemPriceAndTaxCalculation"))
                                        {
                                            Calculation = entry;
                                            continue;
                                        }

                                        if (entry["Type"].Equals("cust.ItemBusinessTransactionDocumentReference"))
                                        {
                                            Reference = entry;
                                            continue;
                                        }

                                        if (entry["Type"].Equals("cust.ItemMainPrice"))
                                        {
                                            MainPrice = entry;
                                            continue;
                                        }

                                        if (entry["Type"].Equals("cust.ItemText"))
                                        {
                                            Text = entry;
                                            continue;
                                        }
                                        if (entry["Type"].Equals("cust.ItemTaxDetail"))
                                        {
                                            Tax = entry;
                                            continue;
                                        }
                                    }

                                    CustInvoiceItem existingcustomerinvoiceitem = taxcontext.CustInvoiceItem.SingleOrDefault(a => a.Item_ObjectID == GeneralItem["ObjectID_Item"].ToString());

                                    if (GeneralItem.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.Item_ObjectID = GeneralItem["ObjectID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ParentObjectID = GeneralItem["ParentObjectID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ID = GeneralItem["ID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_InvID = GeneralItem["InvID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProcessingTypeCode = GeneralItem["ProcessingTypeCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProcessingTypeCodeText = GeneralItem["ProcessingTypeCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProductID = GeneralItem["ProductID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProductTypeCode = GeneralItem["ProductTypeCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProductTypeCodeText = GeneralItem["ProductTypeCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_CashDiscountDeductibleIndicator = GeneralItem["CashDiscountDeductibleIndicator_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_Description = GeneralItem["Description_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_Quantity = (decimal?)(GeneralItem["Quantity_Item"]);
                                        existingcustomerinvoiceitem.Item_QuantityUnitCode = GeneralItem["QuantityUnitCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_QuantityUnitCodeText = GeneralItem["QuantityUnitCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_GrossAmount = (decimal?)(GeneralItem["GrossAmount_Item"]);
                                        existingcustomerinvoiceitem.Item_GrossAmountCurrencyCode = GeneralItem["GrossAmountCurrencyCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_GrossAmountCurrencyCodeText = GeneralItem["GrossAmountCurrencyCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_NetAmount = (decimal?)(GeneralItem["NetAmount_Item"]);
                                        existingcustomerinvoiceitem.Item_NetAmountCurrencyCode = GeneralItem["NetAmountCurrencyCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_NetAmountCurrencyCodeText = GeneralItem["NetAmountCurrencyCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_TaxAmount = (decimal?)(GeneralItem["TaxAmount_Item"]);
                                        existingcustomerinvoiceitem.Item_TaxAmountCurrencyCode = GeneralItem["TaxAmountCurrencyCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_TaxAmountCurrencyCodeText = GeneralItem["TaxAmountCurrencyCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_ProvisionStartDate = (DateTime?)(GeneralItem["ProvisionStartDate_Item"]);
                                        existingcustomerinvoiceitem.Item_ProvisionDate = (DateTime?)(GeneralItem["ProvisionDate_Item"]);
                                        existingcustomerinvoiceitem.Item_SalesOrganisationID = GeneralItem["SalesOrganisationID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_DistributionChannelCode = GeneralItem["DistributionChannelCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_DistributionChannelCodeText = GeneralItem["DistributionChannelCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_SalesOrganisationUUID = GeneralItem["SalesOrganisationUUID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_PartyID = GeneralItem["PartyID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_PartyUUID = GeneralItem["PartyUUID_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCategoryCode = GeneralItem["RoleCategoryCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCategoryCodeText = GeneralItem["RoleCategoryCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCode = GeneralItem["RoleCode_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCode1Text = GeneralItem["RoleCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_PartyID1 = GeneralItem["PartyID1_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_PartyUUID1 = GeneralItem["PartyUUID1_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCategoryCode1Text = GeneralItem["RoleCategoryCode1Text_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCode1 = GeneralItem["RoleCode1_Item"].ToString();
                                        existingcustomerinvoiceitem.Item_RoleCode1Text = GeneralItem["RoleCode1Text_Item"].ToString();
                                    }

                                    if (Calculation.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemPATC_ObjectID = Calculation["ObjectID_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_ParentObjectID = Calculation["ParentObjectID_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_CountryCode = Calculation["CountryCode_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_CountryCodeText = Calculation["CountryCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_TaxJurisdictionCode = Calculation["TaxJurisdictionCode_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_TaxJurisdictionCodeText = Calculation["TaxJurisdictionCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_RegisterDateTime = (DateTime?)(Calculation["RegisterDateTime_Item"]);
                                        existingcustomerinvoiceitem.ItemPATC_TaxationCharacteristicsCode = Calculation["TaxationCharacteristicsCode_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_TaxationCharacteristicsCodeText = Calculation["TaxationCharacteristicsCodeText_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_WTaxationCharacteristicsCode = Calculation["WithholdingTaxationCharacteristicsCode_Item"].ToString();
                                        existingcustomerinvoiceitem.ItemPATC_WTaxationCharacteristicsCodeText = Calculation["WithholdingTaxationCharacteristicsCodeText_Item"].ToString();
                                    }
                                    if (Tax.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemTAX_ObjectID = Tax["ObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_ParentObjectID = Tax["ParentObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_TypeCode = Tax["TypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_TypeCodeText = Tax["TypeCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_RateTypeCode = Tax["RateTypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemTAX_RateTypeCodeText = Tax["RateTypeCodeText"].ToString();
                                    }

                                    if (Reference.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemBTDR_ObjectID = Reference["ObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ParentObjectID = Reference["ParentObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_RelationshipRoleCode = Reference["RelationshipRoleCode"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_RelationshipRoleCodeText = Reference["RelationshipRoleCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ID = Reference["ID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_DeliveryNoteID = Reference["OutboundDeliveryID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_SalesOrderID = Reference["SalesOrderID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ItemID = Reference["ItemID"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ItemTypeCode = Reference["ItemTypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_ItemTypeCodeText = Reference["ItemTypeCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_TypeCode = Reference["TypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemBTDR_TypeCodeText = Reference["TypeCodeText"].ToString();
                                    }

                                    if (MainPrice.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemMP_ObjectID = MainPrice["ObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_ParentObjectID = MainPrice["ParentObjectID"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_CalculatedAmount = (decimal?)(MainPrice["CalculatedAmount"]);
                                        existingcustomerinvoiceitem.ItemMP_CurrencyCode = MainPrice["CurrencyCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_CurrencyCodeText = MainPrice["CurrencyCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_Amount = (decimal?)(MainPrice["Amount"]);
                                        existingcustomerinvoiceitem.ItemMP_currencyCode1 = MainPrice["CurrencyCode1"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_currencyCode1Text = MainPrice["CurrencyCodeText1"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_Quantity = (decimal?)(MainPrice["Quantity"]);
                                        existingcustomerinvoiceitem.ItemMP_unitCode = MainPrice["unitCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_unitCodeText = MainPrice["unitCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_Description = MainPrice["Description"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_EffectiveIndicator = MainPrice["EffectiveIndicator"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_InactivityReasonCode = MainPrice["InactivityReasonCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_InactivityReasonCodeText = MainPrice["InactivityReasonCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_ManuallyChangedIndicator = MainPrice["ManuallyChangedIndicator"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_BaseDecimalValue = (decimal?)(MainPrice["BaseDecimalValue"]);
                                        existingcustomerinvoiceitem.ItemMP_BaseMeasureUnitCode = MainPrice["BaseMeasureUnitCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_BaseMeasureUnitCodeText = MainPrice["BaseMeasureUnitCodeText"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_DecimalValue = (decimal?)(MainPrice["DecimalValue"]);
                                        existingcustomerinvoiceitem.ItemMP_TypeCode = MainPrice["TypeCode"].ToString();
                                        existingcustomerinvoiceitem.ItemMP_TypeCodeText = MainPrice["TypeCodeText"].ToString();
                                    }

                                    if (Text.Count() > 0)
                                    {
                                        existingcustomerinvoiceitem.ItemText_ObjectID = Text["ObjectID"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_ParentObjectID = Text["ParentObjectID"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_Content = Text["Text"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_LanguageCode = Text["LanguageCode"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_LanguageCodeText = Text["LanguageCodeText"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_TypeCode = Text["TypeCode"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_TypeCodeText = Text["TypeCodeText"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_AuthorUUID = Text["AuthorUUID"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_AuthorName = Text["AuthorName"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_CreatedOn = (DateTime?)Text["CreatedOn"] ?? DateTime.MinValue;
                                        existingcustomerinvoiceitem.ItemText_CreatedBy = Text["CreatedBy"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_UpdatedOn = (DateTime?)Text["UpdatedOn"] ?? DateTime.MinValue;
                                        existingcustomerinvoiceitem.ItemText_LastUpdatedBy = Text["LastUpdatedBy"]?.ToString() ?? " ";
                                        existingcustomerinvoiceitem.ItemText_FormattedText = Text["FormattedText"]?.ToString() ?? " ";
                                    }

                                    taxcontext.CustInvoiceItem.Update(existingcustomerinvoiceitem);
                                    Task<int> processTaskOldItem = DataProcessing.processCustInvoiceItemV2(context: taxcontext, existingcustomerinvoiceitem, existingInvoice.LastChangeDateTime);
                                    processTaskOldItem.Wait();
                                }

                                taxcontext.CustInvoice.Update(existingInvoice);
                                Task<int> processTaskOldInvoice = DataProcessing.processCustInvoiceV2(context: taxcontext, rawInvoice: existingInvoice);
                                processTaskOldInvoice.Wait();
                                incNumber++;
                            }
                        }
                        else
                        {
                            customerinvoice.exchangeRate = exchangeRate;
                            customerinvoice.exchangeDate = exchangeDate;

                            customerinvoice.ObjectID = ObjectID;
                            customerinvoice.Date = Date;
                            customerinvoice.InvID = ID;
                            customerinvoice.ReferenceBusinessTransactionDocumentID = ReferenceBusinessTransactionDocumentID;
                            customerinvoice.ProcessingTypeCode = ProcessingTypeCode;
                            customerinvoice.ProcessingTypeCodeText = ProcessingTypeCodeText;
                            customerinvoice.ReleaseStatusCode = ReleaseStatusCode;
                            customerinvoice.ReleaseStatusCodeText = ReleaseStatusCodeText;

                            // Be CI -> Customer Invoice in Processing TypeCode
                            if (!customerinvoice.ProcessingTypeCode.Equals("CI") || !customerinvoice.ReleaseStatusCode.Equals("3")) {
                                continue;

                            }
                            customerinvoice.TypeCode = TypeCode;
                            customerinvoice.TypeCodeText = TypeCodeText;
                            customerinvoice.CancellationDocumentIndicator = CancellationDocumentIndicator;
                            customerinvoice.DeviatingPostingDate = DeviatingPostingDate;
                            customerinvoice.CreationDateTime = CreationDateTime;
                            customerinvoice.ConsistencyStatusCode = ConsistencyStatusCode;
                            customerinvoice.ConsistencyStatusCodeText = ConsistencyStatusCodeText;

                            customerinvoice.ApprovalStatusCode = ApprovalStatusCode;
                            customerinvoice.ApprovalStatusCodeText = ApprovalStatusCodeText;
                            customerinvoice.TotalGrossAmount = TotalGrossAmount;
                            customerinvoice.TotalGrossAmountCurrencyCode = TotalGrossAmountCurrencyCode;
                            customerinvoice.TotalGrossAmountCurrencyCodeText = TotalGrossAmountCurrencyCodeText;
                            customerinvoice.TotalNetAmount = TotalNetAmount;
                            customerinvoice.TotalNetAmountCurrencyCode = TotalNetAmountCurrencyCode;
                            customerinvoice.TotalNetAmountCurrencyCodeText = TotalNetAmountCurrencyCodeText;
                            customerinvoice.TotalTaxAmount = TotalTaxAmount;
                            customerinvoice.TotalTaxAmountCurrencyCode = TotalTaxAmountCurrencyCode;
                            customerinvoice.TotalTaxAmountCurrencyCodeText = TotalTaxAmountCurrencyCodeText;
                            customerinvoice.TextExistsIndicator = TextExistsIndicator;
                            customerinvoice.UUID = UUID;
                            customerinvoice.LegalID = LegalID;
                            customerinvoice.AccountsReceivableDueItemTypeCode = AccountsReceivableDueItemTypeCode;
                            customerinvoice.AccountsReceivableDueItemTypeCodeText = AccountsReceivableDueItemTypeCodeText;
                            customerinvoice.LastChangeDateTime = LastChangeDateTime;
                            customerinvoice.TransferLocationName = TransferLocationName;
                            customerinvoice.ClassificationCode = ClassificationCode;
                            customerinvoice.ClassificationCodeText = ClassificationCodeText;
                            customerinvoice.CurrencyCode = CurrencyCode;
                            customerinvoice.CurrencyCodeText = CurrencyCodeText;
                            customerinvoice.LastChangeDateTime = LastChangeDateTime;
                            customerinvoice.pc_ObjectID = ObjectID_PaymentControl;
                            customerinvoice.pc_ParentObjectID = ParentObjectID_PaymentControl;
                            customerinvoice.pc_PaymentReferenceID = PaymentReferenceID_PaymentControl;
                            customerinvoice.pc_PaymentReferenceTypeCode = PaymentReferenceTypeCode_PaymentControl;
                            customerinvoice.pc_PaymentReferenceTypeCodeText = PaymentReferenceTypeCodeText_PaymentControl;
                            customerinvoice.pc_PaymentFormCode = PaymentFormCode_PaymentControl;
                            customerinvoice.pc_PaymentFormCodeText = PaymentFormCodeText_PaymentControl;
                            customerinvoice.bp_ObjectID = ObjectID_BuyerParty;
                            customerinvoice.bp_ParentObjectID = ParentObjectID_BuyerParty;
                            customerinvoice.bp_PartyID = PartyID_BuyerParty;
                            customerinvoice.bp_FormattedName = FormattedName_BPName;
                            customerinvoice.bp_FormattedPostalAddressDescription = FormattedPostalAddressDescription_BPFormattedAddress;
                            //IP 1
                            customerinvoice.ip_ObjectID = ObjectID_IP[0];
                            customerinvoice.ip_ParentObjectID = ParentObjectID_IP[0];
                            customerinvoice.ip_PartyID = PartyID_IP[0];
                            customerinvoice.ip_PartyTypeCode = PartyTypeCode_IP[0];
                            customerinvoice.ip_PartyTypeCodeText = PartyTypeCodeText_IP[0];
                            customerinvoice.ip_RoleCode = RoleCode_IP[0];
                            customerinvoice.ip_RoleCodeText = RoleCodeText_IP[0];
                            customerinvoice.ip_FormattedName = FormattedName_IPName[0];
                            customerinvoice.ip_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[0];
                            //IP 2
                            if (ObjectID_IP[1] != null)
                            {
                                customerinvoice.ip2_ObjectID = ObjectID_IP[1];
                                customerinvoice.ip2_ParentObjectID = ParentObjectID_IP[1];
                                customerinvoice.ip2_PartyID = PartyID_IP[1];
                                customerinvoice.ip2_PartyTypeCode = PartyTypeCode_IP[1];
                                customerinvoice.ip2_PartyTypeCodeText = PartyTypeCodeText_IP[1];
                                customerinvoice.ip2_RoleCode = RoleCode_IP[1];
                                customerinvoice.ip2_RoleCodeText = RoleCodeText_IP[1];
                                customerinvoice.ip2_FormattedName = FormattedName_IPName[1];
                                customerinvoice.ip2_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[1];
                            }
                            //IP 3
                            if (ObjectID_IP[2] != null)
                            {
                                customerinvoice.ip3_ObjectID = ObjectID_IP[2];
                                customerinvoice.ip3_ParentObjectID = ParentObjectID_IP[2];
                                customerinvoice.ip3_PartyID = PartyID_IP[2];
                                customerinvoice.ip3_PartyTypeCode = PartyTypeCode_IP[2];
                                customerinvoice.ip3_PartyTypeCodeText = PartyTypeCodeText_IP[2];
                                customerinvoice.ip3_RoleCode = RoleCode_IP[2];
                                customerinvoice.ip3_RoleCodeText = RoleCodeText_IP[2];
                                customerinvoice.ip3_FormattedName = FormattedName_IPName[2];
                                customerinvoice.ip3_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[2];
                            }
                            //IP 4
                            if (ObjectID_IP[3] != null)
                            {
                                customerinvoice.ip4_ObjectID = ObjectID_IP[3];
                                customerinvoice.ip4_ParentObjectID = ParentObjectID_IP[3];
                                customerinvoice.ip4_PartyID = PartyID_IP[3];
                                customerinvoice.ip4_PartyTypeCode = PartyTypeCode_IP[3];
                                customerinvoice.ip4_PartyTypeCodeText = PartyTypeCodeText_IP[3];
                                customerinvoice.ip4_RoleCode = RoleCode_IP[3];
                                customerinvoice.ip4_RoleCodeText = RoleCodeText_IP[3];
                                customerinvoice.ip4_FormattedName = FormattedName_IPName[3];
                                customerinvoice.ip4_FormattedPostalAddressDescription = FormattedPostalAddressDescription_IPAddress[3];
                            }
                            customerinvoice.cdt_ObjectID = ObjectID_CDT;
                            customerinvoice.cdt_ParentObjectID = ParentObjectID_CDT;
                            customerinvoice.cdt_PaymentTermsCode = PaymentTermsCode_CDT;
                            customerinvoice.cdt_PaymentTermsCodeText = PaymentTermsCodeText_CDT;
                            customerinvoice.cdt_FullPaymentEndDate = FullPaymentEndDate_CDT;
                            customerinvoice.cdt_PaymentBaselineDate = PaymentBaselineDate_CDT;
                            customerinvoice.patc_ObjectID = ObjectID_PATC;
                            customerinvoice.patc_ParentObjectID = ParentObjectID_PATC;
                            customerinvoice.patc_CurrencyCode = CurrencyCode_PATC;
                            customerinvoice.patc_CurrencyCodeText = CurrencyCodeText_PATC;
                            customerinvoice.patc_PricingProcedureCode = PricingProcedureCode_PATC;
                            customerinvoice.patc_PricingProcedureCodeText = PricingProcedureCodeText_PATC;
                            customerinvoice.bfp_ObjectID = ObjectID_BFP;
                            customerinvoice.bfp_ParentObjectID = ParentObjectID_BFP;
                            customerinvoice.bfp_PartyTypeCode = PartyTypeCode_BFP;
                            customerinvoice.bfp_PartyTypeCodeText = PartyTypeCodeText_BFP;
                            customerinvoice.bfp_PartyID = PartyID_BFP;
                            customerinvoice.bfp_PartyUUID = PartyUUID_BFP;
                            customerinvoice.bfp_RoleCategoryCode = RoleCategoryCode_BFP;
                            customerinvoice.bfp_RoleCategoryCodeText = RoleCategoryCodeText_BFP;
                            customerinvoice.bfp_RoleCode = RoleCode_BFP;
                            customerinvoice.bfp_RoleCodeText = RoleCodeText_BFP;
                            customerinvoice.bfp_AddressHostTypeCode = AddressHostTypeCode_BFP;
                            customerinvoice.bfp_AddressHostTypeCodeText = AddressHostTypeCodeText_BFP;
                            customerinvoice.bfp_AddressHostUUID = AddressHostUUID_BFP;
                            customerinvoice.btp_ObjectID = ObjectID_BTP;
                            customerinvoice.btp_ParentObjectID = ParentObjectID_BTP;
                            customerinvoice.btp_PartyUUID = PartyID_BTP;
                            customerinvoice.btp_RoleCategoryCode = RoleCategoryCode_BTP;
                            customerinvoice.btp_RoleCategoryCodeText = RoleCategoryCodeText_BTP;
                            customerinvoice.btp_RoleCode = RoleCode_BTP;
                            customerinvoice.btp_RoleCodeText = RoleCodeText_BTP;
                            customerinvoice.btp_PartyTypeCode = PartyTypeCode_BTP;
                            customerinvoice.btp_PartyTypeCodeText = PartyTypeCodeText_BTP;
                            customerinvoice.btp_PartyID = PartyID_BTP;
                            customerinvoice.btp_AddressHostUUID = AddressHostUUID_BTP;
                            customerinvoice.btp_AddressHostTypeCode = AddressHostTypeCode_BTP;
                            customerinvoice.btp_AddressHostTypeCodeText = AddressHostTypeCodeText_BTP;
                            customerinvoice.text_ObjectID = Text_ObjectID;
                            customerinvoice.text_ParentObjectID = Text_ParentObjectID;
                            customerinvoice.text_Content = Text_Content;
                            customerinvoice.text_TypeCode = Text_TypeCode;
                            customerinvoice.text_TypeCodeText = Text_TypeCodeText;
                            foreach (var item in itemArray)
                            {
                                CustInvoiceItem customerinvoiceitem = new CustInvoiceItem();
                                if (item == null)
                                {
                                    break;
                                }

                                var GeneralItem = new Dictionary<string, object>();
                                var Calculation = new Dictionary<string, object>();
                                var Reference = new Dictionary<string, object>();
                                var MainPrice = new Dictionary<string, object>();
                                var Tax = new Dictionary<string, object>();
                                var Text = new Dictionary<string, object>();

                                foreach (var entry in item)
                                {
                                    if (entry["Type"].Equals("cust.Item"))
                                    {
                                        GeneralItem = entry;
                                        continue;
                                    }

                                    if (entry["Type"].Equals("cust.ItemPriceAndTaxCalculation"))
                                    {
                                        Calculation = entry;
                                        continue;
                                    }

                                    if (entry["Type"].Equals("cust.ItemBusinessTransactionDocumentReference"))
                                    {
                                        Reference = entry;
                                        continue;
                                    }

                                    if (entry["Type"].Equals("cust.ItemMainPrice"))
                                    {
                                        MainPrice = entry;
                                        continue;
                                    }

                                    if (entry["Type"].Equals("cust.ItemText"))
                                    {
                                        Text = entry;
                                        continue;
                                    }
                                    if (entry["Type"].Equals("cust.ItemTaxDetail"))
                                    {
                                        Tax = entry;
                                        continue;
                                    }
                                }

                                if (GeneralItem.Count() > 0)
                                {
                                    customerinvoiceitem.Item_ObjectID = GeneralItem["ObjectID_Item"].ToString();
                                    customerinvoiceitem.Item_ParentObjectID = GeneralItem["ParentObjectID_Item"].ToString();
                                    customerinvoiceitem.Item_ID = GeneralItem["ID_Item"].ToString();
                                    customerinvoiceitem.Item_InvID = GeneralItem["InvID_Item"].ToString();
                                    customerinvoiceitem.Item_ProcessingTypeCode = GeneralItem["ProcessingTypeCode_Item"].ToString();
                                    customerinvoiceitem.Item_ProcessingTypeCodeText = GeneralItem["ProcessingTypeCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_ProductID = GeneralItem["ProductID_Item"].ToString();
                                    customerinvoiceitem.Item_ProductTypeCode = GeneralItem["ProductTypeCode_Item"].ToString();
                                    customerinvoiceitem.Item_ProductTypeCodeText = GeneralItem["ProductTypeCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_CashDiscountDeductibleIndicator = GeneralItem["CashDiscountDeductibleIndicator_Item"].ToString();
                                    customerinvoiceitem.Item_Description = GeneralItem["Description_Item"].ToString();
                                    customerinvoiceitem.Item_Quantity = (decimal?)(GeneralItem["Quantity_Item"]);
                                    customerinvoiceitem.Item_QuantityUnitCode = GeneralItem["QuantityUnitCode_Item"].ToString();
                                    customerinvoiceitem.Item_QuantityUnitCodeText = GeneralItem["QuantityUnitCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_GrossAmount = (decimal?)(GeneralItem["GrossAmount_Item"]);
                                    customerinvoiceitem.Item_GrossAmountCurrencyCode = GeneralItem["GrossAmountCurrencyCode_Item"].ToString();
                                    customerinvoiceitem.Item_GrossAmountCurrencyCodeText = GeneralItem["GrossAmountCurrencyCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_NetAmount = (decimal?)(GeneralItem["NetAmount_Item"]);
                                    customerinvoiceitem.Item_NetAmountCurrencyCode = GeneralItem["NetAmountCurrencyCode_Item"].ToString();
                                    customerinvoiceitem.Item_NetAmountCurrencyCodeText = GeneralItem["NetAmountCurrencyCode_Item"].ToString();
                                    customerinvoiceitem.Item_TaxAmount = (decimal?)(GeneralItem["TaxAmount_Item"]);
                                    customerinvoiceitem.Item_TaxAmountCurrencyCode = GeneralItem["TaxAmountCurrencyCode_Item"].ToString();
                                    customerinvoiceitem.Item_TaxAmountCurrencyCodeText = GeneralItem["TaxAmountCurrencyCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_ProvisionStartDate = (DateTime?)(GeneralItem["ProvisionStartDate_Item"]);
                                    customerinvoiceitem.Item_ProvisionDate = (DateTime?)(GeneralItem["ProvisionDate_Item"]);
                                    customerinvoiceitem.Item_SalesOrganisationID = GeneralItem["SalesOrganisationID_Item"].ToString();
                                    customerinvoiceitem.Item_DistributionChannelCode = GeneralItem["DistributionChannelCode_Item"].ToString();
                                    customerinvoiceitem.Item_DistributionChannelCodeText = GeneralItem["DistributionChannelCode_Item"].ToString();
                                    customerinvoiceitem.Item_SalesOrganisationUUID = GeneralItem["SalesOrganisationUUID_Item"].ToString();
                                    customerinvoiceitem.Item_PartyID = GeneralItem["PartyID_Item"].ToString();
                                    customerinvoiceitem.Item_PartyUUID = GeneralItem["PartyUUID_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCategoryCode = GeneralItem["RoleCategoryCode_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCategoryCodeText = GeneralItem["RoleCategoryCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCode = GeneralItem["RoleCode_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCode1Text = GeneralItem["RoleCodeText_Item"].ToString();
                                    customerinvoiceitem.Item_PartyID1 = GeneralItem["PartyID1_Item"].ToString();
                                    customerinvoiceitem.Item_PartyUUID1 = GeneralItem["PartyUUID1_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCategoryCode1Text = GeneralItem["RoleCategoryCode1Text_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCode1 = GeneralItem["RoleCode1_Item"].ToString();
                                    customerinvoiceitem.Item_RoleCode1Text = GeneralItem["RoleCode1Text_Item"].ToString();
                                }

                                if (Calculation.Count() > 0)
                                {
                                    customerinvoiceitem.ItemPATC_ObjectID = Calculation["ObjectID_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_ParentObjectID = Calculation["ParentObjectID_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_CountryCode = Calculation["CountryCode_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_CountryCodeText = Calculation["CountryCodeText_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_TaxJurisdictionCode = Calculation["TaxJurisdictionCode_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_TaxJurisdictionCodeText = Calculation["TaxJurisdictionCodeText_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_RegisterDateTime = (DateTime?)(Calculation["RegisterDateTime_Item"]);
                                    customerinvoiceitem.ItemPATC_TaxationCharacteristicsCode = Calculation["TaxationCharacteristicsCode_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_TaxationCharacteristicsCodeText = Calculation["TaxationCharacteristicsCodeText_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_WTaxationCharacteristicsCode = Calculation["WithholdingTaxationCharacteristicsCode_Item"].ToString();
                                    customerinvoiceitem.ItemPATC_WTaxationCharacteristicsCodeText = Calculation["WithholdingTaxationCharacteristicsCodeText_Item"].ToString();
                                }
                                if (Tax.Count() > 0)
                                {
                                    customerinvoiceitem.ItemTAX_ObjectID = Tax["ObjectID"].ToString();
                                    customerinvoiceitem.ItemTAX_ParentObjectID = Tax["ParentObjectID"].ToString();
                                    customerinvoiceitem.ItemTAX_TypeCode = Tax["TypeCode"].ToString();
                                    customerinvoiceitem.ItemTAX_TypeCodeText = Tax["TypeCodeText"].ToString();
                                    customerinvoiceitem.ItemTAX_RateTypeCode = Tax["RateTypeCode"].ToString();
                                    customerinvoiceitem.ItemTAX_RateTypeCodeText = Tax["RateTypeCodeText"].ToString();
                                }

                                if (Reference.Count() > 0)
                                {
                                    customerinvoiceitem.ItemBTDR_ObjectID = Reference["ObjectID"].ToString();
                                    customerinvoiceitem.ItemBTDR_ParentObjectID = Reference["ParentObjectID"].ToString();
                                    customerinvoiceitem.ItemBTDR_RelationshipRoleCode = Reference["RelationshipRoleCode"].ToString();
                                    customerinvoiceitem.ItemBTDR_RelationshipRoleCodeText = Reference["RelationshipRoleCodeText"].ToString();
                                    customerinvoiceitem.ItemBTDR_ID = Reference["ID"].ToString();
                                    customerinvoiceitem.ItemBTDR_DeliveryNoteID = Reference["OutboundDeliveryID"].ToString();
                                    customerinvoiceitem.ItemBTDR_SalesOrderID = Reference["SalesOrderID"].ToString();
                                    customerinvoiceitem.ItemBTDR_ItemID = Reference["ItemID"].ToString();
                                    customerinvoiceitem.ItemBTDR_ItemTypeCode = Reference["ItemTypeCode"].ToString();
                                    customerinvoiceitem.ItemBTDR_ItemTypeCodeText = Reference["ItemTypeCodeText"].ToString();
                                    customerinvoiceitem.ItemBTDR_TypeCode = Reference["TypeCode"].ToString();
                                    customerinvoiceitem.ItemBTDR_TypeCodeText = Reference["TypeCodeText"].ToString();
                                }

                                if (MainPrice.Count() > 0)
                                {
                                    customerinvoiceitem.ItemMP_ObjectID = MainPrice["ObjectID"].ToString();
                                    customerinvoiceitem.ItemMP_ParentObjectID = MainPrice["ParentObjectID"].ToString();
                                    customerinvoiceitem.ItemMP_CalculatedAmount = (decimal?)(MainPrice["CalculatedAmount"]);
                                    customerinvoiceitem.ItemMP_CurrencyCode = MainPrice["CurrencyCode"].ToString();
                                    customerinvoiceitem.ItemMP_CurrencyCodeText = MainPrice["CurrencyCodeText"].ToString();
                                    customerinvoiceitem.ItemMP_Amount = (decimal?)(MainPrice["Amount"]);
                                    customerinvoiceitem.ItemMP_currencyCode1 = MainPrice["CurrencyCode1"].ToString();
                                    customerinvoiceitem.ItemMP_currencyCode1Text = MainPrice["CurrencyCodeText1"].ToString();
                                    customerinvoiceitem.ItemMP_Quantity = (decimal?)(MainPrice["Quantity"]);
                                    customerinvoiceitem.ItemMP_unitCode = MainPrice["unitCode"].ToString();
                                    customerinvoiceitem.ItemMP_unitCodeText = MainPrice["unitCodeText"].ToString();
                                    customerinvoiceitem.ItemMP_Description = MainPrice["Description"].ToString();
                                    customerinvoiceitem.ItemMP_EffectiveIndicator = MainPrice["EffectiveIndicator"].ToString();
                                    customerinvoiceitem.ItemMP_InactivityReasonCode = MainPrice["InactivityReasonCode"].ToString();
                                    customerinvoiceitem.ItemMP_InactivityReasonCodeText = MainPrice["InactivityReasonCodeText"].ToString();
                                    customerinvoiceitem.ItemMP_ManuallyChangedIndicator = MainPrice["ManuallyChangedIndicator"].ToString();
                                    customerinvoiceitem.ItemMP_BaseDecimalValue = (decimal?)(MainPrice["BaseDecimalValue"]);
                                    customerinvoiceitem.ItemMP_BaseMeasureUnitCode = MainPrice["BaseMeasureUnitCode"].ToString();
                                    customerinvoiceitem.ItemMP_BaseMeasureUnitCodeText = MainPrice["BaseMeasureUnitCodeText"].ToString();
                                    customerinvoiceitem.ItemMP_DecimalValue = (decimal?)(MainPrice["DecimalValue"]);
                                    customerinvoiceitem.ItemMP_TypeCode = MainPrice["TypeCode"].ToString();
                                    customerinvoiceitem.ItemMP_TypeCodeText = MainPrice["TypeCodeText"].ToString();
                                }

                                if (Text.Count() > 0)
                                {
                                    customerinvoiceitem.ItemText_ObjectID = Text["ObjectID"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_ParentObjectID = Text["ParentObjectID"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_Content = Text["Text"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_LanguageCode = Text["LanguageCode"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_LanguageCodeText = Text["LanguageCodeText"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_TypeCode = Text["TypeCode"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_TypeCodeText = Text["TypeCodeText"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_AuthorUUID = Text["AuthorUUID"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_AuthorName = Text["AuthorName"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_CreatedOn = (DateTime?)Text["CreatedOn"] ?? DateTime.MinValue;
                                    customerinvoiceitem.ItemText_CreatedBy = Text["CreatedBy"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_UpdatedOn = (DateTime?)Text["UpdatedOn"] ?? DateTime.MinValue;
                                    customerinvoiceitem.ItemText_LastUpdatedBy = Text["LastUpdatedBy"]?.ToString() ?? " ";
                                    customerinvoiceitem.ItemText_FormattedText = Text["FormattedText"]?.ToString() ?? " ";
                                }
                                else {
                                    customerinvoiceitem.ItemText_ObjectID = null;
                                    customerinvoiceitem.ItemText_ParentObjectID = null;

                                    string? SO_ID = customerinvoiceitem.ItemBTDR_SalesOrderID;
                                    if (SO_ID != null) {
                                        JObject fetchResult = this.getFullTextContent_FromSalesOrder(SO_ID);
                                        if (fetchResult != null) {

                                            if (fetchResult.Value<string?>("TypeCode") == "10024") {
                                                customerinvoiceitem.ItemText_Content = fetchResult.Value<string?>("Text");
                                                customerinvoiceitem.ItemText_LanguageCode = fetchResult.Value<string?>("LanguageCode");
                                                customerinvoiceitem.ItemText_LanguageCodeText = fetchResult.Value<string?>("LanguageCodeText");
                                                customerinvoiceitem.ItemText_TypeCode = fetchResult.Value<string?>("TypeCode");
                                                customerinvoiceitem.ItemText_TypeCodeText = fetchResult.Value<string?>("TypeCodeText");

                                                customerinvoiceitem.ItemText_AuthorUUID = fetchResult.Value<string?>("AuthorUUID");
                                                customerinvoiceitem.ItemText_AuthorName = fetchResult.Value<string?>("AuthorName");
                                                customerinvoiceitem.ItemText_CreatedOn = fetchResult.Value<DateTime?>("CreatedOn");
                                                customerinvoiceitem.ItemText_CreatedBy = fetchResult.Value<string?>("CreatedBy");
                                                customerinvoiceitem.ItemText_UpdatedOn = fetchResult.Value<DateTime?>("UpdatedOn");
                                                customerinvoiceitem.ItemText_LastUpdatedBy = fetchResult.Value<string?>("LastUpdatedBy");
                                            }
                                        }
                                    }
                                    
                                }

                                taxcontext.CustInvoiceItem.Add(customerinvoiceitem);
                                Task<int> processTask = DataProcessing.processCustInvoiceItemV2(taxcontext, customerinvoiceitem, customerinvoice.LastChangeDateTime);
                                processTask.Wait();
                                }

                            taxcontext.CustInvoice.Add(customerinvoice);
                            Task<int> processTaskNewInvoice = DataProcessing.processCustInvoiceV2(context: taxcontext, rawInvoice: customerinvoice);
                            processTaskNewInvoice.Wait();
                            incNumber++;
                        }
                    }
                    skip += top;
                }



                int entries = taxcontext.SaveChanges();
                System.Diagnostics.Debug.WriteLine("Save Changes Called");
                cntData = incNumber != 0 ? $"{incNumber} customer(s) updated." : "Data already in database";
                //cntData = $"{entries} customer(s) updated.";
                //if (incNumber > 0) {
                //	 // Task<(int statusCode, string result)> 
                //	 Task<int> processTask = DataProcessing.processCustInvoice(taxcontext);
                //	 processTask.Wait();

                //	 Task<int> processItem = DataProcessing.processCustInvoiceItem(taxcontext);
                //	 processItem.Wait();


                //}
            }

            return cntData;
        }


        public string UpdateCustomerInvoiceAlt(DateOnly tanggalDariString, DateOnly tanggalSampaiString) {


            tanggalSampaiString = tanggalSampaiString.AddDays(1);
            Parameters param = new Parameters();


            string auth = Convert.ToBase64String(Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]));
            string url = param.uriAPI["CustomerInvoiceNew"];

            url = url + "&$expand=PaymentControl,BuyerParty,BuyerParty/BuyerPartyName,BuyerParty/BuyerPartyFormattedAddress,BusinessTransactionDocumentReference,";
            url = url + "InvolvedParty,InvolvedParty/InvolvedPartyDisplayName,InvolvedParty/InvolvedPartyFormattedAddress,CashDiscountTerms,PriceAndTaxCalculation,Item,Item/ItemPriceAndTaxCalculation,Item/ItemPriceAndTaxCalculation/ItemMainPrice,Item/ItemBusinessTransactionDocumentReference,";
            url = url + "Item/ItemOriginCustomerInvoiceItemReference,Item/ItemParty,Item/SalesUnitItemParty,Item/ItemText,BillFromParty,BillToParty,OriginCustomerInvoiceReference,TaxReportingUnitParty,TextContent,Item/ItemPriceAndTaxCalculation/ItemTaxDetail";
            url = url + String.Format("&$filter=Date ge datetime'{0}' and Date le datetime'{1}'",
                                        tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"),
                                        tanggalSampaiString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss"));

            url = url + "&$top=100";
            url = url + "&$skip={0}";

            int skip = 0;


            string tempUrl = "";


            using (HttpClient client = new HttpClient()) {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);

                bool moreRecords = true;


                while (moreRecords)
                {
                    // Create tempUrl
                    tempUrl = String.Format(url, skip);


                    Task<HttpResponseMessage> responseTask = client.GetAsync(tempUrl);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;

                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

                    // If more record
                    moreRecords = jsonEnumerableData.Count == 100;

                    // Iterate through all Invoice in Array

                    foreach (JObject data in jsonEnumerableData)
                    {

                        // Mainly check entry status -> released or not
                        // Check if it needed to update or add


                        // is Exist already ?
                        string? ObjectID = data.Value<JToken>("ObjectID")?.ToString();
                        string? ReleaseStatusCode = data.Value<JToken>("ReleaseStatusCode")?.ToString();
                        Report.Models.CustInvoice custInvoice = this.taxcontext.CustInvoice.SingleOrDefault(c => c.ObjectID == ObjectID);

                        bool addInvoice = false;
                        bool updateInvoice = false;


                        if (custInvoice == null)
                        {
                            addInvoice = true;
                            custInvoice = new Report.Models.CustInvoice();
                        }
                        else if (custInvoice.ReleaseStatusCodeText != ReleaseStatusCode) {
                            // Check status released -> and
                            // then update
                            updateInvoice = true;
                        }

                    }
                    // Iterate next 
                    skip = skip + 100;
                }

            }


            return "200";

        }
        public string UpdateDeliveryNote(DateOnly tanggalDariString, DateOnly tanggalSampaiString, UniversalLockSevice lockSevice)
        {
            int incNumber = 0;
            //int n = 0;
            string cntData = "";

            Parameters param = new Parameters();
            Utils utils = new Utils();

            using (var client = new HttpClient())
            {
                var byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                int top = 100; // Number of records to retrieve in each request
                int skip = 0; // Number of records to skip

                bool moreRecords = true;
                DateTime date = DateTime.MinValue;
                DateTime CurrentDate = DateTime.Now;


                List<CustInvoice> db = new List<CustInvoice>();
                //List<Dictionary<string, object>>[] itemArray = new List<Dictionary<string, object>>[50000];
                lock (lockSevice)
                {
                    while (moreRecords)
                    {
                        string filter = String.Format("&$expand=LogisticPackage,GoodsTagAssignment,ProductRecipientParty,FreightForwarderParty,ShipToLocation,VendorParty,ShippingPeriod,ArrivalPeriod,ShipFromLocation," +
                            "Item,BuyerParty,ProductRecipientParty/PRPDisplayName,FreightForwarderParty/FFPDisplayName,ShipToLocation/STLFormattedAddress,ShipToLocation/STL_PostalAddress,VendorParty/VPDisplayName,ShipFromLocation/SFLDisplayName," +
                            "BuyerParty/BuyerPartyPostalAddress,BuyerParty/BuyerPartyFormattedAddress,Item/ItemDeliveryQuantity,Item/ItemBusinessTransactionDocumentReference,Item/ItemSellerParty,Item/ItemBuyerParty," +
                            "Item/ItemLogisticsRequestResponsibleParty,Item/ItemMaterial,Item/ItemText,Item/ItemSellerParty/ItemSellerPartyName,Item/ItemBuyerParty/ItemBuyerPartyName," +
                            "Item/ItemLogisticsRequestResponsibleParty/ItemLogisticRequestDisplayName,Item/ItemMaterial/ItemMaterialDeliveryQuantity,TextNote" +
                            "&$filter=ArrivalPeriod/StartDateTime ge datetimeoffset'{2}' and ArrivalPeriod/StartDateTime le datetimeoffset'{3}'&$top={0}&$skip={1}",
                            top, skip, tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ssZ"), tanggalSampaiString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'23':'59':'59Z"));
                        string uriTarget = param.uriAPI["DeliveryNote"] + filter;

                        var responseTask = client.GetAsync(uriTarget);
                        responseTask.Wait();

                        var result = responseTask.Result;

                        if (!result.IsSuccessStatusCode)
                        {
                            throw new Exception("Failed to fetch data from OData service.");
                        }

                        var message = result.Content.ReadAsStringAsync();
                        message.Wait();

                        string jsonRaw = message.Result;
                        JObject jsonResponse = JObject.Parse(jsonRaw);
                        JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

                        if (jsonEnumerableData.Count == 0)
                        {
                            moreRecords = false;
                            continue;
                        }

                        foreach (JObject data in jsonEnumerableData)
                        {
                            // Text
                            List<string?> itemTextArrayForce = new List<string?>();


                            DeliveryNote deliverynote = new DeliveryNote();
                            List<Dictionary<string, object>>[] itemArray = new List<Dictionary<string, object>>[50000];
                            List<Dictionary<string, object>> materialDataArray = new List<Dictionary<string, object>>();
                            string? ObjectID = data.Value<JToken>("ObjectID")?.ToString();
                            string? NoteID = data.Value<JToken>("ID")?.ToString();
                            string? DataOriginTypeCode = data.Value<JToken>("DataOriginTypeCode")?.ToString();
                            string? DataOriginTypeCodeText = data.Value<JToken>("DataOriginTypeCodeText")?.ToString();
                            string? ProcessingTypeCode = data.Value<JToken>("ProcessingTypeCode")?.ToString();
                            string? ProcessingTypeCodeText = data.Value<JToken>("ProcessingTypeCodeText")?.ToString();
                            string? CancellationStatusCode = data.Value<JToken>("CancellationStatusCode")?.ToString();
                            string? CancellationStatusCodeText = data.Value<JToken>("CancellationStatusCodeText")?.ToString();
                            string? ConsistencyStatusCode = data.Value<JToken>("ConsistencyStatusCode")?.ToString();
                            string? ConsistencyStatusCodeText = data.Value<JToken>("ConsistencyStatusCodeText")?.ToString();
                            string? DeliveryProcessingStatusCode = data.Value<JToken>("DeliveryProcessingStatusCode")?.ToString();
                            string? DeliveryProcessingStatusCodeText = data.Value<JToken>("DeliveryProcessingStatusCodeText")?.ToString();
                            string? ReleaseStatusCode = data.Value<JToken>("ReleaseStatusCode")?.ToString();
                            string? ReleaseStatusCodeText = data.Value<JToken>("ReleaseStatusCodeText")?.ToString();
                            if (ReleaseStatusCodeText == "Not Released")
                                continue;
                            DateTime? CreationDateTime = data.Value<DateTime?>("CreationDateTime");
                            DateTime? ChangeDate = data.Value<DateTime?>("LastChangeDateTime");
                            //Get Day,Month,Year
                            int? LastModifiedDate = data.Value<DateTime?>("LastChangeDateTime")?.Day;
                            int? LastModifiedMonth = data.Value<DateTime?>("LastChangeDateTime")?.Month;
                            int? LastModifiedYear = data.Value<DateTime?>("LastChangeDateTime")?.Year;

                            string? TypeCode = data.Value<JToken>("TypeCode")?.ToString();
                            string? TypeCodeText = data.Value<JToken>("TypeCodeText")?.ToString();
                            string? TextExistsIndicator = data.Value<JToken>("TextExistsIndicator")?.ToString();
                            string? UUID = data.Value<JToken>("UUID")?.ToString();
                            string? BusinessTransactionDocumentRelationshipRoleCode = data.Value<JToken>("BusinessTransactionDocumentRelationshipRoleCode")?.ToString();
                            string? BusinessTransactionDocumentRelationshipRoleCodeText = data.Value<JToken>("BusinessTransactionDocumentRelationshipRoleCodeText")?.ToString();
                            string? ID5 = data.Value<JToken>("ID5")?.ToString();
                            string? TypeCode2 = data.Value<JToken>("TypeCode2")?.ToString();
                            string? TypeCode2Text = data.Value<JToken>("TypeCode2Text")?.ToString();
                            string? ID6 = data.Value<JToken>("ID6")?.ToString();
                            string? ClassificationCode = data.Value<JToken>("ClassificationCode")?.ToString();
                            string? ClassificationCodeText = data.Value<JToken>("ClassificationCodeText")?.ToString();
                            string? TransferLocationName = data.Value<JToken>("TransferLocationName")?.ToString();
                            string? PickupIndicator = data.Value<JToken>("PickupIndicator")?.ToString();
                            string? ID7 = data.Value<JToken>("ID7")?.ToString();
                            string? InternalID = data.Value<JToken>("InternalID")?.ToString();
                            string? CategoryCode = data.Value<JToken>("CategoryCode")?.ToString();
                            string? CategoryCodeText = data.Value<JToken>("CategoryCodeText")?.ToString();
                            string? ActsAsOrganisationalCentreIndicator = data.Value<JToken>("ActsAsOrganisationalCentreIndicator")?.ToString();
                            string? CreatedFromOrganisationalCentreIndicator = data.Value<JToken>("CreatedFromOrganisationalCentreIndicator")?.ToString();
                            string? LifeCycleStatusCode = data.Value<JToken>("LifeCycleStatusCode")?.ToString();
                            string? LifeCycleStatusCodeText = data.Value<JToken?>("LifeCycleStatusCodeText")?.ToString();
                            DateTime? LastChangeDateTime1 = data.Value<DateTime?>("LastChangeDateTime1");
                            DateTime? CreationDateTime1 = data.Value<DateTime?>("CreationDateTime1");
                            string? BusinessPartnerName = data.Value<JToken>("BusinessPartnerName")?.ToString();
                            string? ContactAllowedCode = data.Value<JToken>("ContactAllowedCode")?.ToString();
                            string? ContactAllowedCodeText = data.Value<JToken>("ContactAllowedCodeText")?.ToString();
                            string? BusinessPartnerFormattedName = data.Value<JToken>("BusinessPartnerFormattedName")?.ToString();
                            string? SortingFormattedName = data.Value<JToken>("SortingFormattedName")?.ToString();
                            string? BirthName = data.Value<JToken>("BirthName")?.ToString();
                            string? FamilyName = data.Value<JToken>("FamilyName")?.ToString();
                            string? FormOfAddressCode = data.Value<JToken>("FormOfAddressCode")?.ToString();
                            string? FormOfAddressCodeText = data.Value<JToken>("FormOfAddressCodeText")?.ToString();
                            string? NickName = data.Value<JToken>("NickName")?.ToString();
                            string? MiddleName = data.Value<JToken>("MiddleName")?.ToString();
                            string? GivenName = data.Value<JToken>("GivenName")?.ToString();
                            string? GenderCode = data.Value<JToken>("GenderCode")?.ToString();
                            string? GenderCodeText = data.Value<JToken>("GenderCodeText")?.ToString();
                            DateTime? BirthDate = data.Value<DateTime?>("BirthDate");
                            string? MaritalStatusCode = data.Value<JToken>("MaritalStatusCode")?.ToString();
                            string? MaritalStatusCodeText = data.Value<JToken>("MaritalStatusCodeText")?.ToString();
                            string? CompanyLegalFormCode = data.Value<JToken>("CompanyLegalFormCode")?.ToString();
                            string? CompanyLegalFormCodeText = data.Value<JToken>("CompanyLegalFormCodeText")?.ToString();
                            string? SecondLineName = data.Value<JToken>("SecondLineName")?.ToString();
                            string? FirstLineName = data.Value<JToken>("FirstLineName")?.ToString();
                            string? ID8 = data.Value<JToken>("ID8")?.ToString();
                            string? WebURI = data.Value<JToken>("WebURI")?.ToString();

                            //ProductRecipientParty = PRP
                            JToken PRP = data.Value<JToken>("ProductRecipientParty");
                            string? PRP_ObjectID = "";
                            string? PRP_ParentObjectID = "";
                            string? PRP_MainIndicator = "";
                            string? PRP_RoleCategoryCode = "";
                            string? PRP_RoleCategoryCodeText = "";
                            string? PRP_PartyID = "";
                            string? PRP_Name = "";
                            string? PRP_languageCode = "";
                            string? PRP_languageCodeText = "";
                            string? PRP_UUID = "";
                            //ProductRecipientParty = PRPname
                            string? PRPName_ObjectID = "";
                            string? PRPName_FormattedName = "";
                            string? PRPName_languageCode = "";
                            string? PRPName_languageCodeText = "";
                            if (PRP.Count() > 1)
                            {
                                PRP_ObjectID = PRP.Value<JToken>("ObjectID")?.ToString();
                                PRP_ParentObjectID = PRP.Value<JToken>("ParentObjectID")?.ToString();
                                PRP_MainIndicator = PRP.Value<JToken>("MainIndicator")?.ToString();
                                PRP_RoleCategoryCode = PRP.Value<JToken>("RoleCategoryCode")?.ToString();
                                PRP_RoleCategoryCodeText = PRP.Value<JToken>("RoleCategoryCodeText")?.ToString();
                                PRP_PartyID = PRP.Value<JToken>("PartyID")?.ToString();

                                // PR
                                PRP_Name = PRP.Value<JToken>("Name")?.ToString();
                                JArray prpDisplayNameArray = PRP.Value<JArray>("PRPDisplayName");
                                if (prpDisplayNameArray.Count() > 0)
                                {
                                    foreach (JToken prpDisplayName in prpDisplayNameArray)
                                    {
                                        PRP_Name = prpDisplayName.Value<string>("FormattedName");
                                    }

                                }


                                PRP_languageCode = PRP.Value<JToken>("languageCode")?.ToString();
                                PRP_languageCodeText = PRP.Value<JToken>("languageCodeText")?.ToString();
                                PRP_UUID = PRP.Value<JToken>("UUID")?.ToString();
                                //ProductRecipientParty = PRPname
                                JToken PRPName = PRP.Value<JToken>("PRPDisplayName");
                                PRPName_ObjectID = PRPName.First().Value<JToken>("ObjectID")?.ToString();
                                PRPName_FormattedName = PRPName.First().Value<JToken>("FormattedName")?.ToString();
                                PRPName_languageCode = PRPName.First().Value<JToken>("languageCode")?.ToString();
                                PRPName_languageCodeText = PRPName.First().Value<JToken>("languageCodeText")?.ToString();
                            }


                            //FreightForwarderParty = FFP
                            JToken FFP = data.Value<JToken>("FreightForwarderParty");
                            string? FFP_ObjectID = "";
                            string? FFP_ParentObjectID = "";
                            string? FFP_MainIndicator = "";
                            string? FFP_Name = "";
                            string? FFP_languageCode = "";
                            string? FFP_languageCodeText = "";
                            string? FFP_PartyID = "";
                            string? FFP_RoleCategoryCode = "";
                            string? FFP_RoleCategoryCodeText = "";
                            string? FFP_UUID = "";
                            //FFPName
                            string? FFPName_ObjectID = "";
                            string? FFPName_FormattedName = "";
                            string? FFPName_languageCode = "";
                            string? FFPName_languageCodeText = "";
                            if (FFP.Count() > 1)
                            {
                                FFP_ObjectID = FFP.Value<JToken>("ObjectID")?.ToString();
                                FFP_ParentObjectID = FFP.Value<JToken>("ParentObjectID")?.ToString();
                                FFP_MainIndicator = FFP.Value<JToken>("MainIndicator")?.ToString();
                                FFP_Name = FFP.Value<JToken>("Name")?.ToString();
                                FFP_languageCode = FFP.Value<JToken>("languageCode")?.ToString();
                                FFP_languageCodeText = FFP.Value<JToken>("languageCodeText")?.ToString();
                                FFP_PartyID = FFP.Value<JToken>("PartyID")?.ToString();
                                FFP_RoleCategoryCode = FFP.Value<JToken>("RoleCategoryCode")?.ToString();
                                FFP_RoleCategoryCodeText = FFP.Value<JToken>("RoleCategoryCodeText")?.ToString();
                                FFP_UUID = FFP.Value<JToken>("UUID")?.ToString();
                                //FFPName
                                JToken FFPName = FFP.Value<JToken>("FFPDisplayName");
                                FFPName_ObjectID = FFPName.First().Value<JToken>("ObjectID")?.ToString();
                                FFPName_FormattedName = FFPName.First().Value<JToken>("FormattedName")?.ToString();
                                FFPName_languageCode = FFPName.First().Value<JToken>("languageCode")?.ToString();
                                FFPName_languageCodeText = FFPName.First().Value<JToken>("languageCodeText")?.ToString();
                            }

                            //STL = Ship To Location
                            JToken STL = data.Value<JToken>("ShipToLocation");
                            string? STL_ObjectID = "";
                            string? STL_ParentObjectID = "";
                            string? STL_PartyID = "";
                            string? STL_LocationID = "";
                            string? STL_RoleCategoryCode = "";
                            string? STL_RoleCategoryCodeText = "";
                            string? STL_UUID = "";
                            //STLAddress
                            string? STLAddress_ObjectID = "";
                            string? STLAddress_FormattedPostalAddressDescription = "";
                            //STLPostalAddress
                            string? STLPA_ObjectID = "";
                            string? STLPA_AStreetSuffixName = "";
                            string? STLPA_CityName = "";
                            string? STLPA_CountryCode = "";
                            string? STLPA_CountryCodeText = "";
                            string? STLPA_StreetPrefixName = "";
                            string? STLPA_StreetSuffixName = "";
                            string? STLPA_StreetName = "";
                            string? STLPA_StreetPostalCode = "";
                            if (STL.Count() > 1)
                            {
                                STL_ObjectID = STL.Value<JToken>("ObjectID")?.ToString();
                                STL_ParentObjectID = STL.Value<JToken>("ParentObjectID")?.ToString();
                                STL_PartyID = STL.Value<JToken>("PartyID")?.ToString();
                                STL_LocationID = STL.Value<JToken>("LocationID")?.ToString();
                                STL_RoleCategoryCode = STL.Value<JToken>("RoleCategoryCode")?.ToString();
                                STL_RoleCategoryCodeText = STL.Value<JToken>("RoleCategoryCodeText")?.ToString();
                                STL_UUID = STL.Value<JToken>("UUID")?.ToString();
                                //STLAddress
                                JToken STLAddress = STL.Value<JToken>("STLFormattedAddress");
                                STLAddress_ObjectID = STLAddress.First().Value<JToken>("ObjectID")?.ToString();
                                STLAddress_FormattedPostalAddressDescription = STLAddress.First().Value<JToken>("FormattedPostalAddressDescription")?.ToString();
                                //STLPostalAddress
                                JToken STLPA = STL.Value<JToken>("STL_PostalAddress");
                                STLPA_ObjectID = STLPA.FirstOrDefault().Value<string>("ObjectID") ?? " ";
                                STLPA_AStreetSuffixName = STLPA.FirstOrDefault().Value<string>("AdditionalStreetSuffixName") ?? " ";
                                STLPA_CityName = STLPA.FirstOrDefault().Value<string>("CityName") ?? " ";
                                STLPA_CountryCode = STLPA.FirstOrDefault().Value<string>("CountryCode") ?? " ";
                                STLPA_CountryCodeText = STLPA.FirstOrDefault().Value<string>("CountryCodeText") ?? " ";
                                STLPA_StreetPrefixName = STLPA.FirstOrDefault().Value<string>("StreetPrefixName") ?? " ";
                                STLPA_StreetSuffixName = STLPA.FirstOrDefault().Value<string>("StreetSuffixName") ?? " ";
                                STLPA_StreetName = STLPA.FirstOrDefault().Value<string>("StreetName") ?? " ";
                                STLPA_StreetPostalCode = STLPA.FirstOrDefault().Value<string>("StreetPostalCode") ?? " ";
                            }

                            //VP = Vendor Party
                            JToken VP = data.Value<JToken>("VendorParty");
                            string? VP_ObjectID = "";
                            string? VP_ParentObjectID = "";
                            string? VP_MainIndicator = "";
                            string? VP_LanguageCode = "";
                            string? VP_LanguageCodeText = "";
                            string? VP_RoleCategoryCode = "";
                            string? VP_RoleCategoryCodeText = "";
                            string? VP_PartyID = "";
                            string? VP_UUID = "";
                            //VPDisplayName
                            string? VPName_ObjectID = "";
                            string? VPName_FormattedName = "";
                            string? VPName_languageCode = "";
                            string? VPName_languageCodeText = "";
                            if (VP.Count() > 1)
                            {
                                VP_ObjectID = VP.Value<JToken>("ObjectID")?.ToString();
                                VP_ParentObjectID = VP.Value<JToken>("ParentObjectID")?.ToString();
                                VP_MainIndicator = VP.Value<JToken>("MainIndicator")?.ToString();
                                VP_LanguageCode = VP.Value<JToken>("languageCode")?.ToString();
                                VP_LanguageCodeText = VP.Value<JToken>("languageCodeText")?.ToString();
                                VP_RoleCategoryCode = VP.Value<JToken>("RoleCategoryCode")?.ToString();
                                VP_RoleCategoryCodeText = VP.Value<JToken>("RoleCategoryCodeText")?.ToString();
                                VP_PartyID = VP.Value<JToken>("PartyID")?.ToString();
                                VP_UUID = VP.Value<JToken>("UUID")?.ToString();
                                //VPDisplayName
                                JToken VPName = VP.Value<JToken>("VPDisplayName");
                                VPName_ObjectID = VPName.First().Value<JToken>("ObjectID")?.ToString();
                                VPName_FormattedName = VPName.First().Value<JToken>("FormattedName")?.ToString();
                                VPName_languageCode = VPName.First().Value<JToken>("languageCode")?.ToString();
                                VPName_languageCodeText = VPName.First().Value<JToken>("languageCodeText")?.ToString();
                            }

                            //SP = ShippingPeriod
                            JToken SP = data.Value<JToken>("ShippingPeriod");
                            string? SP_ObjectID = "";
                            string? SP_ParentObjectID = "";
                            string? SP_timeZoneCode = "";
                            string? SP_timeZoneCodeText = "";
                            DateTime? SP_StartDateTime = DateTime.MinValue;
                            DateTime? SP_EndDateTime = DateTime.MinValue;
                            string? SP_timeZoneCode1 = "";
                            string? SP_timeZoneCode1Text = "";
                            if (SP.Count() > 1)
                            {
                                SP_ObjectID = SP.Value<JToken>("ObjectID")?.ToString();
                                SP_ParentObjectID = SP.Value<JToken>("ParentObjectID")?.ToString();
                                SP_timeZoneCode = SP.Value<JToken>("timeZoneCode")?.ToString();
                                SP_timeZoneCodeText = SP.Value<JToken>("timeZoneCodeText")?.ToString();
                                SP_StartDateTime = SP.Value<DateTime?>("StartDateTime");
                                SP_EndDateTime = SP.Value<DateTime?>("EndDateTime");
                                SP_timeZoneCode1 = SP.Value<JToken>("timeZoneCode1").ToString();
                                SP_timeZoneCode1Text = SP.Value<JToken>("timeZoneCode1Text").ToString();
                            }

                            //AP = ArrivalPeriod
                            JToken AP = data.Value<JToken>("ArrivalPeriod");
                            string? AP_ObjectID = "";
                            string? AP_ParentObjectID = "";
                            string? AP_timeZoneCode = "";
                            string? AP_timeZoneCodeText = "";
                            DateTime? AP_StartDateTime = DateTime.MinValue;
                            string? AP_timeZoneCode2 = "";
                            string? AP_timeZoneCode2Text = "";
                            DateTime? AP_EndDateTime = DateTime.MinValue;
                            if (AP.Count() > 1)
                            {
                                AP_ObjectID = AP.Value<JToken>("ObjectID").ToString();
                                AP_ParentObjectID = AP.Value<JToken>("ParentObjectID").ToString();
                                AP_timeZoneCode = AP.Value<JToken>("timeZoneCode").ToString();
                                AP_timeZoneCodeText = AP.Value<JToken>("timeZoneCodeText").ToString();
                                AP_StartDateTime = AP.Value<DateTime?>("StartDateTime");
                                AP_timeZoneCode2 = AP.Value<JToken>("timeZoneCode2").ToString();
                                AP_timeZoneCode2Text = AP.Value<JToken>("timeZoneCode2Text").ToString();
                                AP_EndDateTime = AP.Value<DateTime?>("EndDateTime");
                            }

                            //SFL = ShipFromLocation
                            JToken SFL = data.Value<JToken>("ShipFromLocation");
                            string? SFL_ObjectID = "";
                            string? SFL_ParentObjectID = "";
                            string? SFL_PartyID = "";
                            string? SFL_LocationID = "";
                            string? SFL_RoleCategoryCode = "";
                            string? SFL_RoleCategoryCodeText = "";
                            string? SFL_UUID = "";
                            string? SFLName_ObjectID = "";
                            string? SFLName_FormattedName = "";
                            string? SFLName_languageCode = "";
                            string? SFLName_languageCodeText = "";
                            if (SFL.Count() > 1)
                            {
                                SFL_ObjectID = SFL.Value<JToken>("ObjectID")?.ToString();
                                SFL_ParentObjectID = SFL.Value<JToken>("ParentObjectID")?.ToString();
                                SFL_PartyID = SFL.Value<JToken>("PartyID")?.ToString();
                                SFL_LocationID = SFL.Value<JToken>("LocationID")?.ToString();
                                SFL_RoleCategoryCode = SFL.Value<JToken>("RoleCategoryCode")?.ToString();
                                SFL_RoleCategoryCodeText = SFL.Value<JToken>("RoleCategoryCodeText")?.ToString();
                                SFL_UUID = SFL.Value<JToken>("UUID")?.ToString();
                                JToken SFLName = SFL.Value<JToken>("SFLDisplayName");
                                SFLName_ObjectID = SFLName.First().Value<JToken>("ObjectID")?.ToString();
                                SFLName_FormattedName = SFLName.First().Value<JToken>("FormattedName")?.ToString();
                                SFLName_languageCode = SFLName.First().Value<JToken>("languageCode")?.ToString();
                                SFLName_languageCodeText = SFLName.First().Value<JToken>("languageCodeText")?.ToString();
                            }

                            //BP = Buyer Party
                            JToken BP = data.Value<JToken>("BuyerParty");
                            string? BP_ObjectID = "";
                            string? BP_ParentObjectID = "";
                            string? BP_Name = "";
                            string? BP_UUID = "";
                            //BPPostal
                            string? BPPostal_ObjectID = "";
                            string? BPPostal_AdditionalCityName = "";
                            string? BPPostal_AdditionalStreetSuffixName = "";
                            string? BPPostal_AdditionalStreetPrefixName = "";
                            string? BPPostal_AddressRepresentationCode = "";
                            string? BPPostal_AddressRepresentationCodeText = "";
                            string? BPPostal_BuildingID = "";
                            string? BPPostal_CareOfName = "";
                            string? BPPostal_CityName = "";
                            string? BPPostal_CompanyPostalCode = "";
                            string? BPPostal_CountryCode = "";
                            string? BPPostal_CountryCodeText = "";
                            string? BPPostal_DistrictName = "";
                            string? BPPostal_CountyName = "";
                            string? BPPostal_FloorID = "";
                            string? BPPostal_HouseID = "";
                            string? BPPostal_StreetName = "";
                            string? BPPostal_StreetPostalCode = "";
                            string? BPPostal_StreetPrefixName = "";
                            string? BPPostal_StreetSuffixName = "";
                            string? BPPostal_RegionCode = "";
                            string? BPPostal_RegionCodeText = "";
                            //BPFormatted
                            string? BPFormatted_ObjectID = "";
                            string? BPFormatted_Address = "";
                            if (BP.Count() > 1)
                            {
                                BP_ObjectID = BP.Value<JToken>("ObjectID")?.ToString();
                                BP_ParentObjectID = BP.Value<JToken>("ParentObjectID")?.ToString();
                                BP_Name = BP.Value<JToken>("Name")?.ToString();
                                BP_UUID = BP.Value<JToken>("UUID")?.ToString();
                                //BPPostal
                                JToken BPPostal = BP.Value<JToken>("BuyerPartyPostalAddress");
                                BPPostal_ObjectID = BPPostal.First().Value<JToken>("ObjectID")?.ToString();
                                BPPostal_AdditionalCityName = BPPostal.First().Value<JToken>("AdditionalCityName")?.ToString();
                                BPPostal_AdditionalStreetSuffixName = BPPostal.First().Value<JToken>("AdditionalStreetSuffixName")?.ToString();
                                BPPostal_AdditionalStreetPrefixName = BPPostal.First().Value<JToken>("AdditionalStreetPrefixName")?.ToString();
                                BPPostal_AddressRepresentationCode = BPPostal.First().Value<JToken>("AddressRepresentationCode")?.ToString();
                                BPPostal_AddressRepresentationCodeText = BPPostal.First().Value<JToken>("AddressRepresentationCodeText")?.ToString();
                                BPPostal_BuildingID = BPPostal.First().Value<JToken>("BuildingID")?.ToString();
                                BPPostal_CareOfName = BPPostal.First().Value<JToken>("CareOfName")?.ToString();
                                BPPostal_CityName = BPPostal.First().Value<JToken>("CityName")?.ToString();
                                BPPostal_CompanyPostalCode = BPPostal.First().Value<JToken>("CompanyPostalCode")?.ToString();
                                BPPostal_CountryCode = BPPostal.First().Value<JToken>("CountryCode")?.ToString();
                                BPPostal_CountryCodeText = BPPostal.First().Value<JToken>("CountryCodeText")?.ToString();
                                BPPostal_DistrictName = BPPostal.First().Value<JToken>("DistrictName")?.ToString();
                                BPPostal_CountyName = BPPostal.First().Value<JToken>("CountyName")?.ToString();
                                BPPostal_FloorID = BPPostal.First().Value<JToken>("FloorID")?.ToString();
                                BPPostal_HouseID = BPPostal.First().Value<JToken>("HouseID")?.ToString();
                                BPPostal_StreetName = BPPostal.First().Value<JToken>("StreetName")?.ToString();
                                BPPostal_StreetPostalCode = BPPostal.First().Value<JToken>("StreetPostalCode")?.ToString();
                                BPPostal_StreetPrefixName = BPPostal.First().Value<JToken>("StreetPrefixName")?.ToString();
                                BPPostal_StreetSuffixName = BPPostal.First().Value<JToken>("StreetSuffixName")?.ToString();
                                BPPostal_RegionCode = BPPostal.First().Value<JToken>("RegionCode")?.ToString();
                                BPPostal_RegionCodeText = BPPostal.First().Value<JToken>("RegionCodeText")?.ToString();
                                //BPFormatted
                                JToken BPFormatted = BP.Value<JToken>("BuyerPartyFormattedAddress");
                                BPFormatted_ObjectID = BPFormatted.First().Value<JToken>("ObjectID")?.ToString();
                                BPFormatted_Address = BPFormatted.First().Value<JToken>("FormattedPostalAddressDescription")?.ToString();
                            }

                            //TN = Text Note
                            JToken TN = data.Value<JToken>("TextNote");
                            //For additional external comment
                            string? Text_AEC = "";
                            string? Text_CI = "";
                            string? TypeCode_Note = "";
                            if (TN.Count() >= 1)
                            {
                                foreach (var note in TN)
                                {
                                    TypeCode_Note = note.Value<string>("TypeCode")?.ToString() ?? "";
                                    if (TypeCode_Note == "10001")
                                    {
                                        Text_AEC = note.Value<string>("Text")?.ToString() ?? "";
                                    }
                                    if (TypeCode_Note == "10024")
                                    {
                                        Text_CI = note.Value<string>("Text")?.ToString() ?? "";
                                    }
                                }
                            }


                            //Item
                            int n = 0;
                            JToken Item = data.Value<JToken>("Item");
                            string? Item_ObjectID = "";
                            string? Item_ParentObjectID = "";
                            string? Item_ID = "";
                            string? Item_Indicator = "";
                            string? Item_UnitCode = "";
                            string? Item_UnitCodeText = "";
                            string? Item_Quantity = "";
                            string? Item_CancellationStatusCode = "";
                            string? Item_CancellationStatusCodeText = "";
                            string? Item_ConsistencyStatusCode = "";
                            string? Item_ConsistencyStatusCodeText = "";
                            string? Item_Identified_Stock_ID = "";
                            DateTime? Item_ExpirationDateTime = DateTime.MinValue;
                            string? ItemQuantity_ObjectID = "";
                            string? itemQuantity_ParentObjectID = "";
                            string? ItemQuantity_UnitCode = "";
                            string? ItemQuantity_UnitCodeText = "";
                            string? ItemQuantity_Quantity = "";
                            if (Item.Count() > 0)
                            {
                                foreach (var item in Item)
                                {


                                    // Get all the text regardless of type 
                                    string? iText = null;
                                    JArray itextCont = item.Value<JArray>("ItemText");
                                    for (int i = 0; i < itextCont.Count(); i++)
                                    {
                                        JToken currText = itextCont[i];
                                        iText = currText.Value<string?>("Text");
                                    }

                                    // Add it to array
                                    if (iText != null)
                                    {
                                        itemTextArrayForce.Add(iText);
                                    }


                                    List<Dictionary<string, object>> itemsData = new List<Dictionary<string, object>>();
                                    List<Dictionary<string, object>> materialData = new List<Dictionary<string, object>>();

                                    string? LineItemID = item.Value<JToken>("ID")?.ToString() ?? " ";

                                    var itemData = new Dictionary<string, object>
                                {
                                    { "Type", "General" },
                                    { "ObjectID_Item", item.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                    { "Item_ParentObjectID", item.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                    { "Item_UUID",item.Value<JToken>("UUID")?.ToString() ?? " " },
                                    { "Item_ID", NoteID },
                                    { "Item_LineItemID", item.Value<JToken>("ID")?.ToString() ?? " " },
                                    { "Item_Indicator", item.Value<JToken>("Indicator")?.ToString() ?? " " },
                                    { "Item_UnitCode", item.Value<JToken>("unitCode")?.ToString() ?? " " },
                                    { "Item_UnitCodeText", item.Value<JToken>("unitCodeText")?.ToString() ?? " " },
                                    { "Item_Quantity", item.Value<JToken>("Quantity")?.ToString() ?? " " },
                                    { "Item_CancellationStatusCode", item.Value<JToken>("CancellationStatusCode")?.ToString() ?? " " },
                                    { "Item_CancellationStatusCodeText", item.Value<JToken>("CancellationStatusCodeText")?.ToString() ?? " " },
                                    { "Item_ConsistencyStatusCode", item.Value<JToken>("ConsistencyStatusCode")?.ToString() ?? " " },
                                    { "Item_ConsistencyStatusCodeText", item.Value<JToken>("ConsistencyStatusCodeText")?.ToString() ?? " " },
                                    { "Item_Identified_Stock_ID", item.Value<JToken>("Identified_Stock_ID")?.ToString() ?? " " },
                                    { "Item_ExpirationDateTime", item.Value<DateTime?>("ExpirationDateTime") ?? DateTime.MinValue },
                                };
                                    itemsData.Add(itemData);



                                    JToken Quantity = item.Value<JToken>("ItemDeliveryQuantity");
                                    var itemData2 = new Dictionary<string, object>
                                {
                                    { "Type", "Quantity" },
                                    { "ObjectID", Quantity.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                    { "ParentObjectID", Quantity.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                    { "UnitCode", Quantity.Value<JToken>("UnitCode")?.ToString() ?? " " },
                                    { "UnitCodeText", Quantity.Value<JToken>("UnitCodeText")?.ToString() ?? " " },
                                    { "Quantity", Quantity.Value<JToken>("Quantity")?.ToString() ?? " " }
                                };
                                    itemsData.Add(itemData2);

                                    JToken Reference = item.Value<JToken>("ItemBusinessTransactionDocumentReference");
                                    foreach (var data3 in Reference)
                                    {
                                        string? TypeCode_Reference = data3.Value<JToken>("TypeCodeText")?.ToString() ?? " ";
                                        string? PO_ID = "";
                                        if (TypeCode_Reference != "Sales Order")
                                        {
                                            continue;
                                        }
                                        foreach (var data4 in Reference)
                                        {
                                            string? TypeCode_ReferencePO = data4.Value<JToken>("TypeCodeText")?.ToString() ?? " ";
                                            if (TypeCode_ReferencePO == "Purchase Order")
                                            {
                                                PO_ID = data4.Value<JToken>("ID")?.ToString() ?? "PO Not Found";
                                            }
                                        }
                                        var itemData3 = new Dictionary<string, object>
                                    {
                                        { "Type", "Reference" },
                                        { "ObjectID", data3.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                        { "ParentObjctID", data3.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                        { "BusinessTransactionDocumentRelationshipRoleCode", data3.Value<JToken>("BusinessTransactionDocumentRelationshipRoleCode")?.ToString() ?? " " },
                                        { "BusinessTransactionDocumentRelationshipRoleCodeText", data3.Value<JToken>("BusinessTransactionDocumentRelationshipRoleCodeText")?.ToString() ?? " " },
                                        { "ID", data3.Value<JToken>("ID")?.ToString() ?? " " },
                                        { "PO_ID", PO_ID },
                                        { "ItemID", data3.Value<JToken>("ItemID")?.ToString() ?? " " },
                                        { "ItemTypeCode", data3.Value<JToken>("ItemTypeCode")?.ToString() ?? " " },
                                        { "ItemTypeCodeText", data3.Value<JToken>("ItemTypeCodeText")?.ToString() ?? " " },
                                        { "TypeCode", data3.Value<JToken>("TypeCode")?.ToString() ?? " " },
                                        { "TypeCodeText", data3.Value<JToken>("TypeCodeText")?.ToString() ?? " " }
                                    };
                                        itemsData.Add(itemData3);
                                    };

                                    JToken Seller = item.Value<JToken>("ItemSellerParty");
                                    JToken SellerName = Seller.Value<JToken>("ItemSellerPartyName");
                                    var itemData4 = new Dictionary<string, object>
                                {
                                    { "Type", "Seller" },
                                    { "ObjectID", Seller.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                    { "ParentObjectID", Seller.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                    { "PartyID", Seller.Value<JToken>("PartyID")?.ToString() ?? " " },
                                    { "PartyTypeCode", Seller.Value<JToken>("PartyTypeCode")?.ToString() ?? " " },
                                    { "PartyTypeCodeText", Seller.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " " },
                                    { "UUID", Seller.Value<JToken>("UUID")?.ToString() ?? " " },
                                    { "Name_ObjectID", SellerName.First().Value<JToken>("ObjectID")?.ToString() ?? " " },
                                    { "Name_FirstLineName", SellerName.First().Value<JToken>("FirstLineName")?.ToString() ?? " " },
                                    { "Name_FourthLineName", SellerName.First().Value<JToken>("FourthLineName")?.ToString() ?? " " },
                                    { "Name_SecondLineName", SellerName.First().Value<JToken>("SecondLineName")?.ToString() ?? " " },
                                    { "Name_ThirdLineName", SellerName.First().Value<JToken>("ThirdLineName")?.ToString() ?? " " }
                                };
                                    itemsData.Add(itemData4);

                                    JToken Buyer = item.Value<JToken>("ItemBuyerParty");
                                    JToken BuyerName = Buyer.Value<JToken>("ItemBuyerPartyName");
                                    var itemData5 = new Dictionary<string, object>
                                {
                                    { "Type", "Buyer" },
                                    { "ObjectID", Buyer.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                    { "ParentObjectID", Buyer.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                    { "PartyID", Buyer.Value<JToken>("PartyID")?.ToString() ?? " " },
                                    { "PartyTypeCode", Buyer.Value<JToken>("PartyTypeCode")?.ToString() ?? " " },
                                    { "PartyTypeCodeText", Buyer.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " " },
                                    { "UUID", Buyer.Value<JToken>("UUID")?.ToString() ?? " " },
                                    { "ObjectID_Name", BuyerName.First().Value<JToken>("ObjectID")?.ToString() ?? " " },
                                    { "FormattedName_Name",BuyerName.First().Value<JToken>("FormattedName")?.ToString() ?? " " },
                                    { "languageCode",BuyerName.First().Value<JToken>("languageCode")?.ToString() ?? " " },
                                    { "languageCodeText",BuyerName.First().Value<JToken>("languageCodeText")?.ToString() ?? " " }
                                };
                                    itemsData.Add(itemData5);

                                    JToken Responsible = item.Value<JToken>("ItemLogisticsRequestResponsibleParty");
                                    JToken RequestName = Responsible.Value<JToken>("ItemLogisticRequestDisplayName");
                                    var itemData6 = new Dictionary<string, object>
                                {
                                    { "Type", "Responsible" },
                                    { "ObjectID", Responsible.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                    { "ParentObjectID", Responsible.Value<JToken>("ParentObjectID")?.ToString() ?? " " },
                                    { "PartyID", Responsible.Value<JToken>("PartyID")?.ToString() ?? " " },
                                    { "PartyTypeCode", Responsible.Value<JToken>("PartyTypeCode")?.ToString() ?? " " },
                                    { "PartyTypeCodeText", Responsible.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " " },
                                    { "UUID", Responsible.Value<JToken>("UUID")?.ToString() ?? " " },
                                    { "ObjectID_Name", RequestName.First().Value<JToken>("ObjectID")?.ToString() ?? " " },
                                    { "FormattedName_Name", RequestName.First().Value<JToken>("FormattedName")?.ToString() ?? " " },
                                    { "languageCode_Name", RequestName.First().Value<JToken>("languageCode")?.ToString() ?? " " },
                                    { "languageCodeText_Name", RequestName.First().Value<JToken>("languageCodeText")?.ToString() ?? " " }
                                };
                                    itemsData.Add(itemData6);

                                    JToken ItemText = item.Value<JToken>("ItemText");
                                    if (ItemText.Count() != 0)
                                    {
                                        foreach (var dataText in ItemText)
                                        {
                                            string TypeCode_data = dataText.Value<string>("TypeCode") ?? " ";
                                            //dataText.Value<string>("Text") ?? " "
                                            if (TypeCode_data == "10024")
                                            {
                                                string NoteText = dataText.Value<string>("Text");
                                                //bool checkLF = NoteText.Contains('\n'); // Line Feed (Paling umum)
                                                //bool checkCR = NoteText.Contains('\r');
                                                //if (checkLF || checkCR)
                                                //{
                                                //    bool status = true;
                                                //}
                                                //dataText.Value<string>("Text").Replace("\n", Environment.NewLine);
                                                var itemData7 = new Dictionary<string, object>
                                            {
                                            { "Type", "Text" },
                                            { "ObjectID", dataText.Value<string>("ObjectID") ?? " " },
                                            { "ParentObjectID", dataText.Value<string>("ParentObjectID") ?? " " },
                                            { "Text", NoteText},
                                            { "CreatedOn", dataText.Value<string>("CreatedOn") ?? "1/1/0001" },
                                            { "UpdatedOn", dataText.Value<string>("UpdatedOn") ?? "1/1/0001" }
                                            };
                                                itemsData.Add(itemData7);
                                            }
                                        }
                                    }

                                    JToken Material = item.Value<JToken>("ItemMaterial");

                                    // Buffer itemMaterial into materialData
                                    // materialDataArray -> will contain all materialData of each item in DeliveryNote
                                    foreach (var jsonMaterialInfo in Material)
                                    {
                                        Dictionary<string, object> itemData7 = new Dictionary<string, object>
                                    {
                                        { "ItemID", NoteID },
                                        { "ObjectID", jsonMaterialInfo.Value<JToken>("ObjectID")?.ToString() ?? " " },
                                        { "LineItemID", LineItemID },
                                        { "ID", jsonMaterialInfo.Value<JToken>("ID")?.ToString() ?? " " }, // Double Check : Material_IdentifiedStockID ??
                                        { "ItemUUID", jsonMaterialInfo.Value<JToken>("ItemUUID")?.ToString() ?? " " },
                                        { "IdentifiedStockTypeCode", jsonMaterialInfo.Value<JToken>("IdentifiedStockTypeCode")?.ToString() ?? " " },
                                        { "IdentifiedStockTypeCodeText", jsonMaterialInfo.Value<JToken>("IdentifiedStockTypeCodeText")?.ToString() ?? " " },
                                        { "ProductID", jsonMaterialInfo.Value<JToken>("ProductID")?.ToString() ?? " " },
                                        { "RequirementSpecificationID", jsonMaterialInfo.Value<JToken>("RequirementSpecificationID")?.ToString() ?? " " },
                                        { "Description", jsonMaterialInfo.Value<JToken>("Description")?.ToString() ?? " " },
                                        { "IdentifiedStockID", jsonMaterialInfo.Value<JToken>("IdentifiedStockID")?.ToString() ?? " " },
                                        { "ExpirationDateTime", (DateTime?)(jsonMaterialInfo.Value<DateTime?>("ExpirationDateTime") ?? DateTime.MinValue) },
                                        { "IdentifiedStockTypeCode1", jsonMaterialInfo.Value<JToken>("IdentifiedStockTypeCode1")?.ToString() ?? " " },
                                        { "IdentifiedStockTypeCode1Text", jsonMaterialInfo.Value<JToken>("IdentifiedStockTypeCode1Text")?.ToString() ?? " " },
                                        { "IdentifiedStockPartyID", jsonMaterialInfo.Value<JToken>("IdentifiedStockPartyID")?.ToString() ?? " " }
                                    };


                                        JToken MaterialQuantity = jsonMaterialInfo.Value<JToken>("ItemMaterialDeliveryQuantity");
                                        itemData7.Add("MaterialQuantity_ObjectID", MaterialQuantity.Value<JToken>("ObjectID")?.ToString() ?? " ");
                                        itemData7.Add("MaterialQuantity_ParentObjectID", MaterialQuantity.Value<JToken>("ParentObjectID")?.ToString() ?? " ");
                                        itemData7.Add("MaterialQuantity_Quantity", (decimal?)MaterialQuantity.Value<JToken>("Quantity") ?? 0);

                                        // not organized by item
                                        // Contain All itemMaterial in DeliveryNote
                                        materialDataArray.Add(itemData7);
                                    }

                                    itemArray[n] = itemsData;
                                    n++;
                                }
                            }

                            var existingDelivNote = taxcontext.DeliveryNote.SingleOrDefault(c => c.Object_ID == ObjectID);
                            //var existingInvoiceItem = taxcontext.CustInvoiceItem.SingleOrDefault(c => c.Item_InvID == ID);

                            int UpdateFlag = 0;
                            var m = 0;

                            if (existingDelivNote != null)
                            {
                                //int ExisingLastChangeDay = existingDelivNote.LastChangeDateTime.Value.Day;
                                //int ExisingLastChangeMonth = existingDelivNote.LastChangeDateTime.Value.Month;
                                //int ExisingLastChangeYear = existingDelivNote.LastChangeDateTime.Value.Year;

                                //if (LastModifiedDate != ExisingLastChangeDay || LastModifiedMonth != ExisingLastChangeMonth || LastModifiedYear != ExisingLastChangeYear)
                                //{
                                //    UpdateFlag = 1;
                                //}
                                if (ChangeDate != existingDelivNote.LastChangeDateTime)
                                {
                                    UpdateFlag = 1;
                                }
                                if (UpdateFlag == 1)
                                {
                                    existingDelivNote.Object_ID = ObjectID;
                                    existingDelivNote.NoteID = NoteID;
                                    existingDelivNote.DataOriginTypeCode = DataOriginTypeCode;
                                    existingDelivNote.DataOriginTypeCodeText = DataOriginTypeCodeText;
                                    existingDelivNote.ProcessingTypeCode = ProcessingTypeCode;
                                    existingDelivNote.ProcessingTypeCodeText = ProcessingTypeCodeText;
                                    existingDelivNote.CancellationStatusCode = CancellationStatusCode;
                                    existingDelivNote.CancellationStatusCodeText = CancellationStatusCodeText;
                                    existingDelivNote.ConsistencyStatusCode = ConsistencyStatusCode;
                                    existingDelivNote.ConsistencyStatusCodeText = ConsistencyStatusCodeText;
                                    existingDelivNote.DeliveryProcessingStatusCode = DeliveryProcessingStatusCode;
                                    existingDelivNote.DeliveryProcessingStatusCodeText = DeliveryProcessingStatusCodeText;
                                    existingDelivNote.ReleaseStatusCode = ReleaseStatusCode;
                                    existingDelivNote.ReleaseStatusCodeText = ReleaseStatusCodeText;
                                    existingDelivNote.CreationDateTime = CreationDateTime;
                                    existingDelivNote.LastChangeDateTime = ChangeDate;
                                    existingDelivNote.TypeCode = TypeCode;
                                    existingDelivNote.TypeCodeText = TypeCodeText;
                                    existingDelivNote.TextExistsIndicator = TextExistsIndicator;
                                    existingDelivNote.UUID = UUID;
                                    existingDelivNote.BusinessTransactionDocumentRelationshipRoleCode = BusinessTransactionDocumentRelationshipRoleCode;
                                    existingDelivNote.BusinessTransactionDocumentRelationshipRoleCodeText = BusinessTransactionDocumentRelationshipRoleCodeText;
                                    existingDelivNote.ID5 = ID5;
                                    existingDelivNote.TypeCode2 = TypeCode2;
                                    existingDelivNote.TypeCode2Text = TypeCode2Text;
                                    existingDelivNote.ID6 = ID6;
                                    existingDelivNote.ClassificationCode = ClassificationCode;
                                    existingDelivNote.ClassificationCodeText = ClassificationCodeText;
                                    existingDelivNote.TransferLocationName = TransferLocationName;
                                    existingDelivNote.PickupIndicator = PickupIndicator;
                                    existingDelivNote.ID7 = ID7;
                                    existingDelivNote.InternalID = InternalID;
                                    existingDelivNote.CategoryCode = CategoryCode;
                                    existingDelivNote.CategoryCodeText = CategoryCodeText;
                                    existingDelivNote.ActsAsOrganisationalCentreIndicator = ActsAsOrganisationalCentreIndicator;
                                    existingDelivNote.CreatedFromOrganisationalCentreIndicator = CreatedFromOrganisationalCentreIndicator;
                                    existingDelivNote.LifeCycleStatusCode = LifeCycleStatusCode;
                                    existingDelivNote.LifeCycleStatusCodeText = LifeCycleStatusCodeText;
                                    existingDelivNote.LastChangeDateTime1 = LastChangeDateTime1;
                                    existingDelivNote.CreationDateTime1 = CreationDateTime1;
                                    existingDelivNote.BusinessPartnerName = BusinessPartnerName;
                                    existingDelivNote.ContactAllowedCode = ContactAllowedCode;
                                    existingDelivNote.ContactAllowedCodeText = ContactAllowedCodeText;
                                    existingDelivNote.BusinessPartnerFormattedName = BusinessPartnerFormattedName;
                                    existingDelivNote.SortingFormattedName = SortingFormattedName;
                                    existingDelivNote.BirthName = BirthName;
                                    existingDelivNote.FamilyName = FamilyName;
                                    existingDelivNote.FormOfAddressCode = FormOfAddressCode;
                                    existingDelivNote.FormOfAddressCodeText = FormOfAddressCodeText;
                                    existingDelivNote.NickName = NickName;
                                    existingDelivNote.MiddleName = MiddleName;
                                    existingDelivNote.GivenName = GivenName;
                                    existingDelivNote.GenderCode = GenderCode;
                                    existingDelivNote.GenderCodeText = GenderCodeText;
                                    existingDelivNote.BirthDate = BirthDate;
                                    existingDelivNote.MaritalStatusCode = MaritalStatusCode;
                                    existingDelivNote.MaritalStatusCodeText = MaritalStatusCodeText;
                                    existingDelivNote.CompanyLegalFormCode = CompanyLegalFormCode;
                                    existingDelivNote.CompanyLegalFormCodeText = CompanyLegalFormCodeText;
                                    existingDelivNote.SecondLineName = SecondLineName;
                                    existingDelivNote.FirstLineName = FirstLineName;
                                    existingDelivNote.ID8 = ID8;
                                    existingDelivNote.WebURI = WebURI;
                                    if (PRPName_ObjectID != null || PRPName_ObjectID != "")
                                    {
                                        existingDelivNote.PRP_ObjectID = PRP_ObjectID;
                                        existingDelivNote.PRP_ParentObjectID = PRP_ParentObjectID;
                                        existingDelivNote.PRP_MainIndicator = PRP_MainIndicator;
                                        existingDelivNote.PRP_RoleCategoryCode = PRP_RoleCategoryCode;
                                        existingDelivNote.PRP_RoleCategoryCodeText = PRP_RoleCategoryCodeText;
                                        existingDelivNote.PRP_PartyID = PRP_PartyID;
                                        existingDelivNote.PRP_Name = PRP_Name;
                                        existingDelivNote.PRP_LanguageCode = PRP_languageCode;
                                        existingDelivNote.PRP_LanguageCodeText = PRP_languageCodeText;
                                        existingDelivNote.PRP_UUID = PRP_UUID;
                                        existingDelivNote.PRPName_ObjectID = PRPName_ObjectID;
                                        existingDelivNote.PRPName_FormattedName = PRPName_FormattedName;
                                        existingDelivNote.PRPName_LanguageCode = PRPName_languageCode;
                                        existingDelivNote.PRPName_LanguageCodeText = PRPName_languageCodeText;
                                    }
                                    if (FFPName_ObjectID != null || FFPName_ObjectID != "")
                                    {
                                        existingDelivNote.FFP_ObjectID = FFP_ObjectID;
                                        existingDelivNote.FFP_ParentObjectID = FFP_ParentObjectID;
                                        existingDelivNote.FFP_MainIndicator = FFP_MainIndicator;
                                        existingDelivNote.FFP_Name = FFP_Name;
                                        existingDelivNote.FFP_LanguageCode = FFP_languageCode;
                                        existingDelivNote.FFP_LanguageCodeText = FFP_languageCodeText;
                                        existingDelivNote.FFP_PartyID = FFP_PartyID;
                                        existingDelivNote.FFP_RoleCategoryCode = FFP_RoleCategoryCode;
                                        existingDelivNote.FFP_RoleCategoryCodeText = FFP_RoleCategoryCodeText;
                                        existingDelivNote.FFP_UUID = FFP_UUID;
                                        existingDelivNote.FFPName_ObjectID = FFPName_ObjectID;
                                        existingDelivNote.FFPName_FormattedName = FFPName_FormattedName;
                                        existingDelivNote.FFPName_LanguageCode = FFPName_languageCode;
                                        existingDelivNote.FFPName_LanguageCodeText = FFPName_languageCodeText;
                                    }
                                    if (STL_ObjectID != null || STL_ObjectID != "")
                                    {
                                        existingDelivNote.STL_ObjectID = STL_ObjectID;
                                        existingDelivNote.STL_ParentObjectID = STL_ParentObjectID;
                                        existingDelivNote.STL_PartyID = STL_PartyID;
                                        existingDelivNote.STL_LocationID = STL_LocationID;
                                        existingDelivNote.STL_RoleCategoryCode = STL_RoleCategoryCode;
                                        existingDelivNote.STL_RoleCategoryCodeText = STL_RoleCategoryCodeText;
                                        existingDelivNote.STL_UUID = STL_UUID;
                                        existingDelivNote.STLAddress_ObjectID = STLAddress_ObjectID;
                                        existingDelivNote.STLAddress_FormattedAddress = STLAddress_FormattedPostalAddressDescription;
                                        existingDelivNote.STLPA_ObjectID = STLPA_ObjectID;
                                        existingDelivNote.STLPA_AStreetSuffixName = STLPA_AStreetSuffixName;
                                        existingDelivNote.STLPA_CityName = STLPA_CityName;
                                        existingDelivNote.STLPA_CountryCode = STLPA_CountryCode;
                                        existingDelivNote.STLPA_CountryCodeText = STLPA_CountryCodeText;
                                        existingDelivNote.STLPA_StreetPrefixName = STLPA_StreetPrefixName;
                                        existingDelivNote.STLPA_StreetSuffixName = STLPA_StreetSuffixName;
                                        existingDelivNote.STLPA_StreetName = STLPA_StreetName;
                                        existingDelivNote.STLPA_StreetPostalCode = STLPA_StreetPostalCode;
                                    }
                                    if (VP_ObjectID != null | VP_ObjectID != "")
                                    {
                                        existingDelivNote.VP_ObjectID = VP_ObjectID;
                                        existingDelivNote.VP_ParentObjectID = VP_ParentObjectID;
                                        existingDelivNote.VP_MainIndicator = VP_MainIndicator;
                                        existingDelivNote.VP_LanguageCode = VP_LanguageCode;
                                        existingDelivNote.VP_LanguageCodeText = VP_LanguageCodeText;
                                        existingDelivNote.VP_RoleCategoryCode = VP_RoleCategoryCode;
                                        existingDelivNote.VP_RoleCategoryCodeText = VP_RoleCategoryCodeText;
                                        existingDelivNote.VP_PartyID = VP_PartyID;
                                        existingDelivNote.VP_UUID = VP_UUID;
                                        existingDelivNote.VPName_ObjectID = VPName_ObjectID;
                                        existingDelivNote.VPName_FormattedName = VPName_FormattedName;
                                        existingDelivNote.VPName_LanguageCode = VPName_languageCode;
                                        existingDelivNote.VPName_LanguageCodeText = VPName_languageCodeText;

                                    }
                                    if (SP_ObjectID != null || SP_ObjectID != "")
                                    {
                                        existingDelivNote.SP_ObjectID = SP_ObjectID;
                                        existingDelivNote.SP_ParentObjectID = SP_ParentObjectID;
                                        existingDelivNote.SP_TimeZoneCode = SP_timeZoneCode;
                                        existingDelivNote.SP_TimeZoneCodeText = SP_timeZoneCodeText;
                                        existingDelivNote.SP_StartDateTime = SP_StartDateTime;
                                        existingDelivNote.SP_EndDateTime = SP_EndDateTime;
                                        existingDelivNote.SP_timeZoneCode1 = SP_timeZoneCode1;
                                        existingDelivNote.SP_timeZoneCode1Text = SP_timeZoneCode1Text;
                                    }
                                    if (AP_ObjectID != null || AP_ObjectID != "")
                                    {
                                        existingDelivNote.AP_ObjectID = AP_ObjectID;
                                        existingDelivNote.AP_ParentObjectID = AP_ParentObjectID;
                                        existingDelivNote.AP_TimeZoneCode = AP_timeZoneCode;
                                        existingDelivNote.AP_TimeZoneCodeText = AP_timeZoneCodeText;
                                        existingDelivNote.AP_StartDateTime = AP_StartDateTime;
                                        existingDelivNote.AP_timeZoneCode2 = AP_timeZoneCode2;
                                        existingDelivNote.AP_timeZoneCode2Text = AP_timeZoneCode2Text;
                                    }
                                    if (SFL_ObjectID != null || SFL_ObjectID != "")
                                    {
                                        existingDelivNote.SFL_ObjectID = SFL_ObjectID;
                                        existingDelivNote.SFL_ParentObjectID = SFL_ParentObjectID;
                                        existingDelivNote.SFL_PartyID = SFL_PartyID;
                                        existingDelivNote.SFL_LocationID = SFL_LocationID;
                                        existingDelivNote.SFL_RoleCategoryCode = SFL_RoleCategoryCode;
                                        existingDelivNote.SFL_RoleCategoryCodeText = SFL_RoleCategoryCodeText;
                                        existingDelivNote.SFLName_ObjectID = SFLName_ObjectID;
                                        existingDelivNote.SFLName_FormattedName = SFLName_FormattedName;
                                        existingDelivNote.SFLName_LanguageCode = SFLName_languageCode;
                                        existingDelivNote.SFLName_LanguageCodeText = SFLName_languageCodeText;
                                    }
                                    if (BP_ObjectID != null || BP_ObjectID != "")
                                    {
                                        existingDelivNote.BP_ObjectID = BP_ObjectID;
                                        existingDelivNote.BP_ParentObjectID = BP_ParentObjectID;
                                        existingDelivNote.BP_Name = BP_Name;
                                        existingDelivNote.BP_UUID = BP_UUID;
                                        existingDelivNote.BPPostalAddress_ObjectID = BPPostal_ObjectID;
                                        existingDelivNote.BPPostalAddress_AdditionalCityName = BPPostal_AdditionalCityName;
                                        existingDelivNote.BPPostalAddress_AdditionalStreetSuffixName = BPPostal_AdditionalStreetSuffixName;
                                        existingDelivNote.BPPostalAddress_AdditionalStreetPrefixName = BPPostal_AdditionalStreetPrefixName;
                                        existingDelivNote.BPPostalAddress_AddressRepresentationCode = BPPostal_AddressRepresentationCode;
                                        existingDelivNote.BPPostalAddress_AddressRepresentationCodeText = BPPostal_AddressRepresentationCodeText;
                                        existingDelivNote.BPPostalAddress_BuildingID = BPPostal_BuildingID;
                                        existingDelivNote.BPPostalAddress_CareofName = BPPostal_CareOfName;
                                        existingDelivNote.BPPostalAddress_CityName = BPPostal_CityName;
                                        existingDelivNote.BPPostalAddress_CompanyPostalCode = BPPostal_CompanyPostalCode;
                                        existingDelivNote.BPPostalAddress_CountryCode = BPPostal_CountryCode;
                                        existingDelivNote.BPPostalAddress_CountryCodeText = BPPostal_CountryCodeText;
                                        existingDelivNote.BPPostalAddress_DistrictName = BPPostal_DistrictName;
                                        existingDelivNote.BPPostalAddress_CountyName = BPPostal_CountyName;
                                        existingDelivNote.BPPostalAddress_FloorID = BPPostal_FloorID;
                                        existingDelivNote.BPPostalAddress_HouseID = BPPostal_HouseID;
                                        existingDelivNote.BPPostalAddress_StreetName = BPPostal_StreetName;
                                        existingDelivNote.BPPOstalAddress_StreetPostalCode = BPPostal_StreetPostalCode;
                                        existingDelivNote.BPPostalAddress_StreetPrefixName = BPPostal_StreetPrefixName;
                                        existingDelivNote.BPPostalAddress_StreetSuffixName = BPPostal_StreetSuffixName;
                                        existingDelivNote.BPPostalAddress_RegionCode = BPPostal_RegionCode;
                                        existingDelivNote.BPPostalAddress_RegionCodeText = BPPostal_RegionCodeText;
                                        existingDelivNote.BPFormattedAddress_ObjectID = BPFormatted_ObjectID;
                                        existingDelivNote.BPFormattedAddress_FormattedPostalAddressDescription = BPFormatted_Address;
                                    }
                                    existingDelivNote.TN_Text_AEC = Text_AEC;
                                    existingDelivNote.TN_Text_CI = Text_CI;

                                    foreach (var item in itemArray)
                                    {
                                        if (item == null)
                                        {
                                            break;
                                        }

                                        var GeneralItem = new Dictionary<string, object>();

                                        bool stop = false;
                                        for (int i = 0; i < item.Count() && !stop; i++)
                                        {
                                            if (item[i]["Type"] == "General")
                                            {
                                                GeneralItem = item[i];
                                                stop = true;
                                            }
                                        }

                                        DeliveryNoteItem deliverynoteitem = taxcontext.DeliveryNoteItem.SingleOrDefault(c => c.Item_ObjectID == GeneralItem["ObjectID_Item"].ToString());
                                        if (item == null)
                                        {
                                            break;
                                        }
                                        if (GeneralItem.Count() != 0)
                                        {
                                            deliverynoteitem.Item_ObjectID = GeneralItem["ObjectID_Item"].ToString();
                                            deliverynoteitem.Item_ParentObjectID = GeneralItem["Item_ParentObjectID"].ToString();
                                            deliverynoteitem.Item_UUID = GeneralItem["Item_UUID"].ToString();
                                            deliverynoteitem.Item_NoteID = GeneralItem["Item_ID"].ToString();
                                            deliverynoteitem.Item_LineItemID = GeneralItem["Item_LineItemID"].ToString();
                                            deliverynoteitem.Item_Indicator = GeneralItem["Item_Indicator"].ToString();
                                            deliverynoteitem.Item_UnitCode = GeneralItem["Item_UnitCode"].ToString();
                                            deliverynoteitem.Item_UnitCodeText = GeneralItem["Item_UnitCodeText"].ToString();
                                            deliverynoteitem.Item_Quantity = GeneralItem["Item_Quantity"].ToString();
                                            deliverynoteitem.Item_CancellationStatusCode = GeneralItem["Item_CancellationStatusCode"].ToString();
                                            deliverynoteitem.Item_CancellationStatusCodeText = GeneralItem["Item_CancellationStatusCodeText"].ToString();
                                            deliverynoteitem.Item_ConsistencyStatusCode = GeneralItem["Item_ConsistencyStatusCode"].ToString();
                                            deliverynoteitem.Item_ConsistencyStatusCodeText = GeneralItem["Item_ConsistencyStatusCodeText"].ToString();
                                            deliverynoteitem.Item_IdentifiedStockID = GeneralItem["Item_Identified_Stock_ID"].ToString();
                                            deliverynoteitem.Item_ExpirationDateTime = (DateTime?)(GeneralItem["Item_ExpirationDateTime"]);
                                        }

                                        var Quantity = new Dictionary<string, object>();

                                        stop = false;
                                        for (int i = 0; i < item.Count() && !stop; i++)
                                        {
                                            if (item[i]["Type"] == "Quantity")
                                            {
                                                Quantity = item[i];
                                                stop = true;
                                            }
                                        }

                                        if (Quantity.Count() != 0)
                                        {
                                            deliverynoteitem.ItemQuantity_ObjectID = Quantity["ObjectID"].ToString();
                                            deliverynoteitem.ItemQuantity_ParentObjectID = Quantity["ParentObjectID"].ToString();
                                            deliverynoteitem.ItemQuantity_unitCode = Quantity["UnitCode"].ToString();
                                            deliverynoteitem.ItemQuantity_unitCodeText = Quantity["UnitCode"].ToString();
                                            deliverynoteitem.ItemQuantity_Quantity = Quantity["Quantity"].ToString();
                                        }

                                        var Reference = new Dictionary<string, object>();

                                        stop = false;
                                        for (int i = 0; i < item.Count() && !stop; i++)
                                        {
                                            if (item[i]["Type"] == "Reference")
                                            {
                                                Reference = item[i];
                                                stop = true;
                                            }
                                        }

                                        if (Reference.Count() != 0)
                                        {
                                            deliverynoteitem.ItemReference_ObjectID = Reference["ObjectID"].ToString();
                                            deliverynoteitem.ItemReference_ParentObjectID = Reference["ParentObjctID"].ToString();
                                            deliverynoteitem.ItemReference_DocumentRelationshipRoleCode = Reference["BusinessTransactionDocumentRelationshipRoleCode"].ToString();
                                            deliverynoteitem.ItemReference_DocumentRelationshipRoleCodeText = Reference["BusinessTransactionDocumentRelationshipRoleCode"].ToString();
                                            deliverynoteitem.ItemReference_ID = Reference["ID"].ToString();
                                            deliverynoteitem.ItemReference_PoID = Reference["PO_ID"].ToString();
                                            deliverynoteitem.ItemReference_ItemID = Reference["ItemID"].ToString();
                                            deliverynoteitem.ItemReference_ItemTypeCode = Reference["ItemTypeCode"].ToString();
                                            deliverynoteitem.ItemReference_ItemTypeCodeText = Reference["ItemTypeCodeText"].ToString();
                                            deliverynoteitem.ItemReference_TypeCode = Reference["TypeCode"].ToString();
                                            deliverynoteitem.ItemReference_TypeCodeText = Reference["TypeCodeText"].ToString();
                                        }

                                        var Seller = new Dictionary<string, object>();

                                        stop = false;
                                        for (int i = 0; i < item.Count() && !stop; i++)
                                        {
                                            if (item[i]["Type"] == "Seller")
                                            {
                                                Seller = item[i];
                                                stop = true;
                                            }
                                        }

                                        if (Seller.Count() != 0)
                                        {
                                            deliverynoteitem.ItemSPName_ObjectID = Seller["ObjectID"].ToString();
                                            deliverynoteitem.ItemSP_ParentObjectID = Seller["ParentObjectID"].ToString();
                                            deliverynoteitem.ItemSP_PartyID = Seller["PartyID"].ToString();
                                            deliverynoteitem.ItemSP_PartyTypeCode = Seller["PartyTypeCode"].ToString();
                                            deliverynoteitem.ItemSP_PartyTypeCodeText = Seller["PartyTypeCodeText"].ToString();
                                            deliverynoteitem.ItemSP_UUID = Seller["UUID"].ToString();
                                            deliverynoteitem.ItemSPName_ObjectID = Seller["Name_ObjectID"].ToString();
                                            deliverynoteitem.ItemSPName_FirstLineName = Seller["Name_FirstLineName"].ToString();
                                            deliverynoteitem.ItemSPName_FourthLineName = Seller["Name_FourthLineName"].ToString();
                                            deliverynoteitem.ItemSPName_SecondLineName = Seller["Name_SecondLineName"].ToString();
                                            deliverynoteitem.ItemSPName_ThirdLineName = Seller["Name_ThirdLineName"].ToString();
                                        }

                                        var Buyer = new Dictionary<string, object>();

                                        stop = false;
                                        for (int i = 0; i < item.Count() && !stop; i++)
                                        {
                                            if (item[i]["Type"] == "Buyer")
                                            {
                                                Buyer = item[i];
                                                stop = true;
                                            }
                                        }

                                        if (Buyer.Count() != 0)
                                        {
                                            deliverynoteitem.ItemBP_ObjectID = Buyer["ObjectID"].ToString();
                                            deliverynoteitem.ItemBP_ParentObjectID = Buyer["ParentObjectID"].ToString();
                                            deliverynoteitem.ItemBP_PartyID = Buyer["PartyID"].ToString();
                                            deliverynoteitem.ItemBP_PartyTypeCode = Buyer["PartyTypeCode"].ToString();
                                            deliverynoteitem.ItemBP_PartyTypeCodeText = Buyer["PartyTypeCodeText"].ToString();
                                            deliverynoteitem.ItemBP_UUID = Buyer["UUID"].ToString();
                                            deliverynoteitem.ItemBPName_ObjectID = Buyer["ObjectID_Name"].ToString();
                                            deliverynoteitem.ItemBPName_FormattedName = Buyer["FormattedName_Name"].ToString();
                                            deliverynoteitem.ItemBPName_LanguageCode = Buyer["languageCode"].ToString();
                                            deliverynoteitem.ItemBPName_LanguageCodeText = Buyer["languageCodeText"].ToString();
                                        }

                                        var Responsible = new Dictionary<string, object>();

                                        stop = false;
                                        for (int i = 0; i < item.Count() && !stop; i++)
                                        {
                                            if (item[i]["Type"] == "Responsible")
                                            {
                                                Responsible = item[i];
                                                stop = true;
                                            }
                                        }

                                        if (Responsible.Count() != 0)
                                        {
                                            deliverynoteitem.ItemRP_ObjectID = Responsible["ObjectID"].ToString();
                                            deliverynoteitem.ItemRP_ParentObjectID = Responsible["ParentObjectID"].ToString();
                                            deliverynoteitem.ItemRP_PartyID = Responsible["PartyID"].ToString();
                                            deliverynoteitem.ItemRP_PartyTypeCode = Responsible["PartyTypeCode"].ToString();
                                            deliverynoteitem.ItemRP_PartyTypeCodeText = Responsible["PartyTypeCodeText"].ToString();
                                            deliverynoteitem.ItemRP_UUID = Responsible["UUID"].ToString();
                                            deliverynoteitem.ItemRPName_ObjectID = Responsible["ObjectID_Name"].ToString();
                                            deliverynoteitem.ItemRPName_FormattedName = Responsible["FormattedName_Name"].ToString();
                                        }

                                        var Text = new Dictionary<string, object>();

                                        stop = false;
                                        for (int i = 0; i < item.Count() && !stop; i++)
                                        {
                                            if (item[i]["Type"] == "Text")
                                            {
                                                Text = item[i];
                                                stop = true;
                                            }
                                        }

                                        if (Text.Count() != 0)
                                        {
                                            deliverynoteitem.ItemText_Object_ID = Text["ObjectID"].ToString();
                                            deliverynoteitem.ItemText_ParentObjectID = Text["ParentObjectID"].ToString();
                                            deliverynoteitem.ItemText_Text = Text["Text"].ToString();
                                            // deliverynoteitem.ItemText_Text = (string) Text["Text"];



                                        }
                                        else
                                        {
                                            // InCase of NULL
                                            if (deliverynoteitem.ItemText_Text == null
                                             || deliverynoteitem.ItemText_Text == " "
                                             || deliverynoteitem.ItemText_Text == "")
                                            {
                                                if (itemTextArrayForce.Count >= 1)
                                                {
                                                    deliverynoteitem.ItemText_Text = itemTextArrayForce[0];
                                                }
                                                else
                                                {
                                                    // Failure to get Data -> fallback call so
                                                    string SaleOrderID = deliverynoteitem.ItemReference_ID;


                                                    // now call other function to get ItemText -> Customer Information
                                                    string? container = this.getItemText_FromSalesOrder(SaleOrderID);

                                                    if (container != null)
                                                    {
                                                        deliverynoteitem.ItemText_Text = container;
                                                    }
                                                }
                                            }

                                        }

                                        // DeliveryNoteMaterialDetail
                                        foreach (Dictionary<string, object> itemMaterialDetail in materialDataArray)
                                        {
                                            // itemMaterialDetail contain data necesarry to 
                                            // construct DeliveryNoteMaterialDetail object
                                            if (deliverynoteitem.Item_UUID == itemMaterialDetail["ItemUUID"].ToString())
                                            {
                                                DeliveryNoteMaterialDetail materialDetail = taxcontext.DeliveryNoteMaterialDetail.FirstOrDefault(a => a.Material_ObjectID == itemMaterialDetail["ObjectID"].ToString());
                                                if(materialDetail == null)
                                                {
                                                    materialDetail = taxcontext.DeliveryNoteMaterialDetail.FirstOrDefault(a => a.Material_IdentifiedStockID == itemMaterialDetail["ID"].ToString());
                                                }
                                                materialDetail.Material_LineItemID = itemMaterialDetail["LineItemID"].ToString();
                                                materialDetail.Material_NoteID = itemMaterialDetail["ItemID"].ToString();
                                                materialDetail.Material_ObjectID = itemMaterialDetail["ObjectID"].ToString();
                                                materialDetail.Material_IdentifiedStockID = itemMaterialDetail["ID"].ToString();
                                                materialDetail.Material_IdentifiedStockTypeCode = itemMaterialDetail["IdentifiedStockTypeCode"].ToString();
                                                materialDetail.Material_IdentifiedStockTypeCodeText = itemMaterialDetail["IdentifiedStockTypeCodeText"].ToString();
                                                materialDetail.Material_ProductID = itemMaterialDetail["ProductID"].ToString();
                                                materialDetail.Material_RequirementSpecificationID = itemMaterialDetail["RequirementSpecificationID"].ToString();
                                                materialDetail.Material_Description = itemMaterialDetail["Description"].ToString();

                                                // Need to be casted into DateTime?
                                                // from object type
                                                materialDetail.Material_ExpirationDateTime = (DateTime?)itemMaterialDetail["ExpirationDateTime"];
                                                materialDetail.Material_IdentifiedStockTypeCode1 = itemMaterialDetail["IdentifiedStockTypeCode1"].ToString();
                                                materialDetail.Material_IdentifiedStockTypeCode1Text = itemMaterialDetail["IdentifiedStockTypeCode1Text"].ToString();

                                                materialDetail.Material_IdentifiedStockPartyID = itemMaterialDetail["IdentifiedStockPartyID"].ToString();
                                                materialDetail.MaterialQuantity_ObjectID = itemMaterialDetail["MaterialQuantity_ObjectID"].ToString();
                                                materialDetail.MaterialQuantity_ParentObjectID = itemMaterialDetail["MaterialQuantity_ParentObjectID"].ToString();
                                                materialDetail.MaterialQuantity_Quantity = (decimal)itemMaterialDetail["MaterialQuantity_Quantity"];

                                                // Using DbContext from ByDSync class
                                                // to add new DeliveryNoteMaterialDetail
                                                // into localDb
                                                this.taxcontext.DeliveryNoteMaterialDetail.Update(materialDetail);
                                                Task<int> processTask2 = DataProcessing.processDeliveryNoteItem(taxcontext, materialDetail, deliverynoteitem, ChangeDate);
                                                processTask2.Wait();
                                            }
                                        }
                                        taxcontext.DeliveryNoteItem.Update(deliverynoteitem);

                                    }

                                    Task<int> processTask = DataProcessing.processDeliveryNote(taxcontext, existingDelivNote);
                                    taxcontext.DeliveryNote.Update(existingDelivNote);
                                    processTask.Wait();
                                    incNumber++;
                                }
                            }
                            else
                            {
                                deliverynote.Object_ID = ObjectID;
                                deliverynote.NoteID = NoteID;
                                deliverynote.DataOriginTypeCode = DataOriginTypeCode;
                                deliverynote.DataOriginTypeCodeText = DataOriginTypeCodeText;
                                deliverynote.ProcessingTypeCode = ProcessingTypeCode;
                                deliverynote.ProcessingTypeCodeText = ProcessingTypeCodeText;
                                deliverynote.CancellationStatusCode = CancellationStatusCode;
                                deliverynote.CancellationStatusCodeText = CancellationStatusCodeText;
                                deliverynote.ConsistencyStatusCode = ConsistencyStatusCode;
                                deliverynote.ConsistencyStatusCodeText = ConsistencyStatusCodeText;
                                deliverynote.DeliveryProcessingStatusCode = DeliveryProcessingStatusCode;
                                deliverynote.DeliveryProcessingStatusCodeText = DeliveryProcessingStatusCodeText;
                                deliverynote.ReleaseStatusCode = ReleaseStatusCode;
                                deliverynote.ReleaseStatusCodeText = ReleaseStatusCodeText;
                                deliverynote.CreationDateTime = CreationDateTime;
                                deliverynote.LastChangeDateTime = ChangeDate;
                                deliverynote.TypeCode = TypeCode;
                                deliverynote.TypeCodeText = TypeCodeText;
                                deliverynote.TextExistsIndicator = TextExistsIndicator;
                                deliverynote.UUID = UUID;
                                deliverynote.BusinessTransactionDocumentRelationshipRoleCode = BusinessTransactionDocumentRelationshipRoleCode;
                                deliverynote.BusinessTransactionDocumentRelationshipRoleCodeText = BusinessTransactionDocumentRelationshipRoleCodeText;
                                deliverynote.ID5 = ID5;
                                deliverynote.TypeCode2 = TypeCode2;
                                deliverynote.TypeCode2Text = TypeCode2Text;
                                deliverynote.ID6 = ID6;
                                deliverynote.ClassificationCode = ClassificationCode;
                                deliverynote.ClassificationCodeText = ClassificationCodeText;
                                deliverynote.TransferLocationName = TransferLocationName;
                                deliverynote.PickupIndicator = PickupIndicator;
                                deliverynote.ID7 = ID7;
                                deliverynote.InternalID = InternalID;
                                deliverynote.CategoryCode = CategoryCode;
                                deliverynote.CategoryCodeText = CategoryCodeText;
                                deliverynote.ActsAsOrganisationalCentreIndicator = ActsAsOrganisationalCentreIndicator;
                                deliverynote.CreatedFromOrganisationalCentreIndicator = CreatedFromOrganisationalCentreIndicator;
                                deliverynote.LifeCycleStatusCode = LifeCycleStatusCode;
                                deliverynote.LifeCycleStatusCodeText = LifeCycleStatusCodeText;
                                deliverynote.LastChangeDateTime1 = LastChangeDateTime1;
                                deliverynote.CreationDateTime1 = CreationDateTime1;
                                deliverynote.BusinessPartnerName = BusinessPartnerName;
                                deliverynote.ContactAllowedCode = ContactAllowedCode;
                                deliverynote.ContactAllowedCodeText = ContactAllowedCodeText;
                                deliverynote.BusinessPartnerFormattedName = BusinessPartnerFormattedName;
                                deliverynote.SortingFormattedName = SortingFormattedName;
                                deliverynote.BirthName = BirthName;
                                deliverynote.FamilyName = FamilyName;
                                deliverynote.FormOfAddressCode = FormOfAddressCode;
                                deliverynote.FormOfAddressCodeText = FormOfAddressCodeText;
                                deliverynote.NickName = NickName;
                                deliverynote.MiddleName = MiddleName;
                                deliverynote.GivenName = GivenName;
                                deliverynote.GenderCode = GenderCode;
                                deliverynote.GenderCodeText = GenderCodeText;
                                deliverynote.BirthDate = BirthDate;
                                deliverynote.MaritalStatusCode = MaritalStatusCode;
                                deliverynote.MaritalStatusCodeText = MaritalStatusCodeText;
                                deliverynote.CompanyLegalFormCode = CompanyLegalFormCode;
                                deliverynote.CompanyLegalFormCodeText = CompanyLegalFormCodeText;
                                deliverynote.SecondLineName = SecondLineName;
                                deliverynote.FirstLineName = FirstLineName;
                                deliverynote.ID8 = ID8;
                                deliverynote.WebURI = WebURI;
                                if (PRPName_ObjectID != null || PRPName_ObjectID != "")
                                {
                                    deliverynote.PRP_ObjectID = PRP_ObjectID;
                                    deliverynote.PRP_ParentObjectID = PRP_ParentObjectID;
                                    deliverynote.PRP_MainIndicator = PRP_MainIndicator;
                                    deliverynote.PRP_RoleCategoryCode = PRP_RoleCategoryCode;
                                    deliverynote.PRP_RoleCategoryCodeText = PRP_RoleCategoryCodeText;
                                    deliverynote.PRP_PartyID = PRP_PartyID;
                                    deliverynote.PRP_Name = PRP_Name;
                                    deliverynote.PRP_LanguageCode = PRP_languageCode;
                                    deliverynote.PRP_LanguageCodeText = PRP_languageCodeText;
                                    deliverynote.PRP_UUID = PRP_UUID;
                                    deliverynote.PRPName_ObjectID = PRPName_ObjectID;
                                    deliverynote.PRPName_FormattedName = PRPName_FormattedName;
                                    deliverynote.PRPName_LanguageCode = PRPName_languageCode;
                                    deliverynote.PRPName_LanguageCodeText = PRPName_languageCodeText;
                                }
                                if (FFPName_ObjectID != null || FFPName_ObjectID != "")
                                {
                                    deliverynote.FFP_ObjectID = FFP_ObjectID;
                                    deliverynote.FFP_ParentObjectID = FFP_ParentObjectID;
                                    deliverynote.FFP_MainIndicator = FFP_MainIndicator;
                                    deliverynote.FFP_Name = FFP_Name;
                                    deliverynote.FFP_LanguageCode = FFP_languageCode;
                                    deliverynote.FFP_LanguageCodeText = FFP_languageCodeText;
                                    deliverynote.FFP_PartyID = FFP_PartyID;
                                    deliverynote.FFP_RoleCategoryCode = FFP_RoleCategoryCode;
                                    deliverynote.FFP_RoleCategoryCodeText = FFP_RoleCategoryCodeText;
                                    deliverynote.FFP_UUID = FFP_UUID;
                                    deliverynote.FFPName_ObjectID = FFPName_ObjectID;
                                    deliverynote.FFPName_FormattedName = FFPName_FormattedName;
                                    deliverynote.FFPName_LanguageCode = FFPName_languageCode;
                                    deliverynote.FFPName_LanguageCodeText = FFPName_languageCodeText;
                                }
                                if (STL_ObjectID != null || STL_ObjectID != "")
                                {
                                    deliverynote.STL_ObjectID = STL_ObjectID;
                                    deliverynote.STL_ParentObjectID = STL_ParentObjectID;
                                    deliverynote.STL_PartyID = STL_PartyID;
                                    deliverynote.STL_LocationID = STL_LocationID;
                                    deliverynote.STL_RoleCategoryCode = STL_RoleCategoryCode;
                                    deliverynote.STL_RoleCategoryCodeText = STL_RoleCategoryCodeText;
                                    deliverynote.STL_UUID = STL_UUID;
                                    deliverynote.STLAddress_ObjectID = STLAddress_ObjectID;
                                    deliverynote.STLAddress_FormattedAddress = STLAddress_FormattedPostalAddressDescription;
                                    deliverynote.STLPA_ObjectID = STLPA_ObjectID;
                                    deliverynote.STLPA_AStreetSuffixName = STLPA_AStreetSuffixName;
                                    deliverynote.STLPA_CityName = STLPA_CityName;
                                    deliverynote.STLPA_CountryCode = STLPA_CountryCode;
                                    deliverynote.STLPA_CountryCodeText = STLPA_CountryCodeText;
                                    deliverynote.STLPA_StreetPrefixName = STLPA_StreetPrefixName;
                                    deliverynote.STLPA_StreetSuffixName = STLPA_StreetSuffixName;
                                    deliverynote.STLPA_StreetName = STLPA_StreetName;
                                    deliverynote.STLPA_StreetPostalCode = STLPA_StreetPostalCode;
                                }
                                if (VP_ObjectID != null | VP_ObjectID != "")
                                {
                                    deliverynote.VP_ObjectID = VP_ObjectID;
                                    deliverynote.VP_ParentObjectID = VP_ParentObjectID;
                                    deliverynote.VP_MainIndicator = VP_MainIndicator;
                                    deliverynote.VP_LanguageCode = VP_LanguageCode;
                                    deliverynote.VP_LanguageCodeText = VP_LanguageCodeText;
                                    deliverynote.VP_RoleCategoryCode = VP_RoleCategoryCode;
                                    deliverynote.VP_RoleCategoryCodeText = VP_RoleCategoryCodeText;
                                    deliverynote.VP_PartyID = VP_PartyID;
                                    deliverynote.VP_UUID = VP_UUID;
                                    deliverynote.VPName_ObjectID = VPName_ObjectID;
                                    deliverynote.VPName_FormattedName = VPName_FormattedName;
                                    deliverynote.VPName_LanguageCode = VPName_languageCode;
                                    deliverynote.VPName_LanguageCodeText = VPName_languageCodeText;

                                }
                                if (SP_ObjectID != null || SP_ObjectID != "")
                                {
                                    deliverynote.SP_ObjectID = SP_ObjectID;
                                    deliverynote.SP_ParentObjectID = SP_ParentObjectID;
                                    deliverynote.SP_TimeZoneCode = SP_timeZoneCode;
                                    deliverynote.SP_TimeZoneCodeText = SP_timeZoneCodeText;
                                    deliverynote.SP_StartDateTime = SP_StartDateTime;
                                    deliverynote.SP_EndDateTime = SP_EndDateTime;
                                    deliverynote.SP_timeZoneCode1 = SP_timeZoneCode1;
                                    deliverynote.SP_timeZoneCode1Text = SP_timeZoneCode1Text;
                                }
                                if (AP_ObjectID != null || AP_ObjectID != "")
                                {
                                    deliverynote.AP_ObjectID = AP_ObjectID;
                                    deliverynote.AP_ParentObjectID = AP_ParentObjectID;
                                    deliverynote.AP_TimeZoneCode = AP_timeZoneCode;
                                    deliverynote.AP_TimeZoneCodeText = AP_timeZoneCodeText;
                                    deliverynote.AP_StartDateTime = AP_StartDateTime;
                                    deliverynote.AP_timeZoneCode2 = AP_timeZoneCode2;
                                    deliverynote.AP_timeZoneCode2Text = AP_timeZoneCode2Text;
                                }
                                if (SFL_ObjectID != null || SFL_ObjectID != "")
                                {
                                    deliverynote.SFL_ObjectID = SFL_ObjectID;
                                    deliverynote.SFL_ParentObjectID = SFL_ParentObjectID;
                                    deliverynote.SFL_PartyID = SFL_PartyID;
                                    deliverynote.SFL_LocationID = SFL_LocationID;
                                    deliverynote.SFL_RoleCategoryCode = SFL_RoleCategoryCode;
                                    deliverynote.SFL_RoleCategoryCodeText = SFL_RoleCategoryCodeText;
                                    deliverynote.SFLName_ObjectID = SFLName_ObjectID;
                                    deliverynote.SFLName_FormattedName = SFLName_FormattedName;
                                    deliverynote.SFLName_LanguageCode = SFLName_languageCode;
                                    deliverynote.SFLName_LanguageCodeText = SFLName_languageCodeText;
                                }
                                if (BP_ObjectID != null || BP_ObjectID != "")
                                {
                                    deliverynote.BP_ObjectID = BP_ObjectID;
                                    deliverynote.BP_ParentObjectID = BP_ParentObjectID;
                                    deliverynote.BP_Name = BP_Name;
                                    deliverynote.BP_UUID = BP_UUID;
                                    deliverynote.BPPostalAddress_ObjectID = BPPostal_ObjectID;
                                    deliverynote.BPPostalAddress_AdditionalCityName = BPPostal_AdditionalCityName;
                                    deliverynote.BPPostalAddress_AdditionalStreetSuffixName = BPPostal_AdditionalStreetSuffixName;
                                    deliverynote.BPPostalAddress_AdditionalStreetPrefixName = BPPostal_AdditionalStreetPrefixName;
                                    deliverynote.BPPostalAddress_AddressRepresentationCode = BPPostal_AddressRepresentationCode;
                                    deliverynote.BPPostalAddress_AddressRepresentationCodeText = BPPostal_AddressRepresentationCodeText;
                                    deliverynote.BPPostalAddress_BuildingID = BPPostal_BuildingID;
                                    deliverynote.BPPostalAddress_CareofName = BPPostal_CareOfName;
                                    deliverynote.BPPostalAddress_CityName = BPPostal_CityName;
                                    deliverynote.BPPostalAddress_CompanyPostalCode = BPPostal_CompanyPostalCode;
                                    deliverynote.BPPostalAddress_CountryCode = BPPostal_CountryCode;
                                    deliverynote.BPPostalAddress_CountryCodeText = BPPostal_CountryCodeText;
                                    deliverynote.BPPostalAddress_DistrictName = BPPostal_DistrictName;
                                    deliverynote.BPPostalAddress_CountyName = BPPostal_CountyName;
                                    deliverynote.BPPostalAddress_FloorID = BPPostal_FloorID;
                                    deliverynote.BPPostalAddress_HouseID = BPPostal_HouseID;
                                    deliverynote.BPPostalAddress_StreetName = BPPostal_StreetName;
                                    deliverynote.BPPOstalAddress_StreetPostalCode = BPPostal_StreetPostalCode;
                                    deliverynote.BPPostalAddress_StreetPrefixName = BPPostal_StreetPrefixName;
                                    deliverynote.BPPostalAddress_StreetSuffixName = BPPostal_StreetSuffixName;
                                    deliverynote.BPPostalAddress_RegionCode = BPPostal_RegionCode;
                                    deliverynote.BPPostalAddress_RegionCodeText = BPPostal_RegionCodeText;
                                    deliverynote.BPFormattedAddress_ObjectID = BPFormatted_ObjectID;
                                    deliverynote.BPFormattedAddress_FormattedPostalAddressDescription = BPFormatted_Address;
                                }
                                deliverynote.TN_Text_AEC = Text_AEC;
                                deliverynote.TN_Text_CI = Text_CI;

                                foreach (var item in itemArray)
                                {
                                    DeliveryNoteItem deliverynoteitem = new DeliveryNoteItem();
                                    if (item == null)
                                    {
                                        break;
                                    }

                                    var GeneralItem = new Dictionary<string, object>();

                                    bool stop = false;
                                    for (int i = 0; i < item.Count() && !stop; i++)
                                    {
                                        if (item[i]["Type"] == "General")
                                        {
                                            GeneralItem = item[i];
                                            stop = true;
                                        }
                                    }
                                    if (GeneralItem.Count() != 0)
                                    {
                                        deliverynoteitem.Item_ObjectID = GeneralItem["ObjectID_Item"].ToString();
                                        deliverynoteitem.Item_ParentObjectID = GeneralItem["Item_ParentObjectID"].ToString();
                                        deliverynoteitem.Item_UUID = GeneralItem["Item_UUID"].ToString();
                                        deliverynoteitem.Item_NoteID = GeneralItem["Item_ID"].ToString();
                                        deliverynoteitem.Item_LineItemID = GeneralItem["Item_LineItemID"].ToString();
                                        deliverynoteitem.Item_Indicator = GeneralItem["Item_Indicator"].ToString();
                                        deliverynoteitem.Item_UnitCode = GeneralItem["Item_UnitCode"].ToString();
                                        deliverynoteitem.Item_UnitCodeText = GeneralItem["Item_UnitCodeText"].ToString();
                                        deliverynoteitem.Item_Quantity = GeneralItem["Item_Quantity"].ToString();
                                        deliverynoteitem.Item_CancellationStatusCode = GeneralItem["Item_CancellationStatusCode"].ToString();
                                        deliverynoteitem.Item_CancellationStatusCodeText = GeneralItem["Item_CancellationStatusCodeText"].ToString();
                                        deliverynoteitem.Item_ConsistencyStatusCode = GeneralItem["Item_ConsistencyStatusCode"].ToString();
                                        deliverynoteitem.Item_ConsistencyStatusCodeText = GeneralItem["Item_ConsistencyStatusCodeText"].ToString();
                                        deliverynoteitem.Item_IdentifiedStockID = GeneralItem["Item_Identified_Stock_ID"].ToString();
                                        deliverynoteitem.Item_ExpirationDateTime = (DateTime?)(GeneralItem["Item_ExpirationDateTime"]);
                                    }

                                    var Quantity = new Dictionary<string, object>();

                                    stop = false;
                                    for (int i = 0; i < item.Count() && !stop; i++)
                                    {
                                        if (item[i]["Type"] == "Quantity")
                                        {
                                            Quantity = item[i];
                                            stop = true;
                                        }
                                    }

                                    if (Quantity.Count() != 0)
                                    {
                                        deliverynoteitem.ItemQuantity_ObjectID = Quantity["ObjectID"].ToString();
                                        deliverynoteitem.ItemQuantity_ParentObjectID = Quantity["ParentObjectID"].ToString();
                                        deliverynoteitem.ItemQuantity_unitCode = Quantity["UnitCode"].ToString();
                                        deliverynoteitem.ItemQuantity_unitCodeText = Quantity["UnitCode"].ToString();
                                        deliverynoteitem.ItemQuantity_Quantity = Quantity["Quantity"].ToString();
                                    }

                                    var Reference = new Dictionary<string, object>();

                                    stop = false;
                                    for (int i = 0; i < item.Count() && !stop; i++)
                                    {
                                        if (item[i]["Type"] == "Reference")
                                        {
                                            Reference = item[i];
                                            stop = true;
                                        }
                                    }

                                    if (Reference.Count() != 0)
                                    {
                                        deliverynoteitem.ItemReference_ObjectID = Reference["ObjectID"].ToString();
                                        deliverynoteitem.ItemReference_ParentObjectID = Reference["ParentObjctID"].ToString();
                                        deliverynoteitem.ItemReference_DocumentRelationshipRoleCode = Reference["BusinessTransactionDocumentRelationshipRoleCode"].ToString();
                                        deliverynoteitem.ItemReference_DocumentRelationshipRoleCodeText = Reference["BusinessTransactionDocumentRelationshipRoleCode"].ToString();
                                        deliverynoteitem.ItemReference_ID = Reference["ID"].ToString();
                                        deliverynoteitem.ItemReference_PoID = Reference["PO_ID"].ToString();
                                        deliverynoteitem.ItemReference_ItemID = Reference["ItemID"].ToString();
                                        deliverynoteitem.ItemReference_ItemTypeCode = Reference["ItemTypeCode"].ToString();
                                        deliverynoteitem.ItemReference_ItemTypeCodeText = Reference["ItemTypeCodeText"].ToString();
                                        deliverynoteitem.ItemReference_TypeCode = Reference["TypeCode"].ToString();
                                        deliverynoteitem.ItemReference_TypeCodeText = Reference["TypeCodeText"].ToString();
                                    }

                                    var Seller = new Dictionary<string, object>();

                                    stop = false;
                                    for (int i = 0; i < item.Count() && !stop; i++)
                                    {
                                        if (item[i]["Type"] == "Seller")
                                        {
                                            Seller = item[i];
                                            stop = true;
                                        }
                                    }

                                    if (Seller.Count() != 0)
                                    {
                                        deliverynoteitem.ItemSPName_ObjectID = Seller["ObjectID"].ToString();
                                        deliverynoteitem.ItemSP_ParentObjectID = Seller["ParentObjectID"].ToString();
                                        deliverynoteitem.ItemSP_PartyID = Seller["PartyID"].ToString();
                                        deliverynoteitem.ItemSP_PartyTypeCode = Seller["PartyTypeCode"].ToString();
                                        deliverynoteitem.ItemSP_PartyTypeCodeText = Seller["PartyTypeCodeText"].ToString();
                                        deliverynoteitem.ItemSP_UUID = Seller["UUID"].ToString();
                                        deliverynoteitem.ItemSPName_ObjectID = Seller["Name_ObjectID"].ToString();
                                        deliverynoteitem.ItemSPName_FirstLineName = Seller["Name_FirstLineName"].ToString();
                                        deliverynoteitem.ItemSPName_FourthLineName = Seller["Name_FourthLineName"].ToString();
                                        deliverynoteitem.ItemSPName_SecondLineName = Seller["Name_SecondLineName"].ToString();
                                        deliverynoteitem.ItemSPName_ThirdLineName = Seller["Name_ThirdLineName"].ToString();
                                    }

                                    var Buyer = new Dictionary<string, object>();

                                    stop = false;
                                    for (int i = 0; i < item.Count() && !stop; i++)
                                    {
                                        if (item[i]["Type"] == "Buyer")
                                        {
                                            Buyer = item[i];
                                            stop = true;
                                        }
                                    }

                                    if (Buyer.Count() != 0)
                                    {
                                        deliverynoteitem.ItemBP_ObjectID = Buyer["ObjectID"].ToString();
                                        deliverynoteitem.ItemBP_ParentObjectID = Buyer["ParentObjectID"].ToString();
                                        deliverynoteitem.ItemBP_PartyID = Buyer["PartyID"].ToString();
                                        deliverynoteitem.ItemBP_PartyTypeCode = Buyer["PartyTypeCode"].ToString();
                                        deliverynoteitem.ItemBP_PartyTypeCodeText = Buyer["PartyTypeCodeText"].ToString();
                                        deliverynoteitem.ItemBP_UUID = Buyer["UUID"].ToString();
                                        deliverynoteitem.ItemBPName_ObjectID = Buyer["ObjectID_Name"].ToString();
                                        deliverynoteitem.ItemBPName_FormattedName = Buyer["FormattedName_Name"].ToString();
                                        deliverynoteitem.ItemBPName_LanguageCode = Buyer["languageCode"].ToString();
                                        deliverynoteitem.ItemBPName_LanguageCodeText = Buyer["languageCodeText"].ToString();
                                    }

                                    var Responsible = new Dictionary<string, object>();

                                    stop = false;
                                    for (int i = 0; i < item.Count() && !stop; i++)
                                    {
                                        if (item[i]["Type"] == "Responsible")
                                        {
                                            Responsible = item[i];
                                            stop = true;
                                        }
                                    }

                                    if (Responsible.Count() != 0)
                                    {
                                        deliverynoteitem.ItemRP_ObjectID = Responsible["ObjectID"].ToString();
                                        deliverynoteitem.ItemRP_ParentObjectID = Responsible["ParentObjectID"].ToString();
                                        deliverynoteitem.ItemRP_PartyID = Responsible["PartyID"].ToString();
                                        deliverynoteitem.ItemRP_PartyTypeCode = Responsible["PartyTypeCode"].ToString();
                                        deliverynoteitem.ItemRP_PartyTypeCodeText = Responsible["PartyTypeCodeText"].ToString();
                                        deliverynoteitem.ItemRP_UUID = Responsible["UUID"].ToString();
                                        deliverynoteitem.ItemRPName_ObjectID = Responsible["ObjectID_Name"].ToString();
                                        deliverynoteitem.ItemRPName_FormattedName = Responsible["FormattedName_Name"].ToString();
                                    }

                                    var Text = new Dictionary<string, object>();

                                    stop = false;
                                    for (int i = 0; i < item.Count() && !stop; i++)
                                    {
                                        if (item[i]["Type"] == "Text")
                                        {
                                            Text = item[i];
                                            stop = true;
                                        }
                                    }

                                    if (Text.Count() != 0)
                                    {
                                        deliverynoteitem.ItemText_Object_ID = Text["ObjectID"].ToString();
                                        deliverynoteitem.ItemText_ParentObjectID = Text["ParentObjectID"].ToString();
                                        deliverynoteitem.ItemText_Text = Text["Text"].ToString();
                                        // deliverynoteitem.ItemText_Text = (string) Text["Text"];

                                    }
                                    else
                                    {
                                        // InCase of NULL
                                        if (deliverynoteitem.ItemText_Text == null
                                         || deliverynoteitem.ItemText_Text == " "
                                         || deliverynoteitem.ItemText_Text == "")
                                        {
                                            if (itemTextArrayForce.Count >= 1)
                                            {
                                                deliverynoteitem.ItemText_Text = itemTextArrayForce[0];
                                            }
                                            else
                                            {
                                                // Failure to get Data -> fallback call so
                                                string SaleOrderID = deliverynoteitem.ItemReference_ID;


                                                // now call other function to get ItemText -> Customer Information
                                                string? container = this.getItemText_FromSalesOrder(SaleOrderID);

                                                if (container != null)
                                                {
                                                    deliverynoteitem.ItemText_Text = container;
                                                }

                                            }


                                        }

                                    }

                                    // DeliveryNoteMaterialDetail
                                    foreach (Dictionary<string, object> itemMaterialDetail in materialDataArray)
                                    {
                                        // itemMaterialDetail contain data necesarry to 
                                        // construct DeliveryNoteMaterialDetail object
                                        if (deliverynoteitem.Item_UUID == itemMaterialDetail["ItemUUID"].ToString())
                                        {
                                            DeliveryNoteMaterialDetail materialDetail = new DeliveryNoteMaterialDetail();
                                            materialDetail.Material_LineItemID = itemMaterialDetail["LineItemID"].ToString();
                                            materialDetail.Material_NoteID = itemMaterialDetail["ItemID"].ToString();
                                            materialDetail.Material_ObjectID = itemMaterialDetail["ObjectID"].ToString();
                                            materialDetail.Material_IdentifiedStockID = itemMaterialDetail["ID"].ToString();
                                            materialDetail.Material_IdentifiedStockTypeCode = itemMaterialDetail["IdentifiedStockTypeCode"].ToString();
                                            materialDetail.Material_IdentifiedStockTypeCodeText = itemMaterialDetail["IdentifiedStockTypeCodeText"].ToString();
                                            materialDetail.Material_ProductID = itemMaterialDetail["ProductID"].ToString();
                                            materialDetail.Material_RequirementSpecificationID = itemMaterialDetail["RequirementSpecificationID"].ToString();
                                            materialDetail.Material_Description = itemMaterialDetail["Description"].ToString();

                                            // Need to be casted into DateTime?
                                            // from object type
                                            materialDetail.Material_ExpirationDateTime = (DateTime?)itemMaterialDetail["ExpirationDateTime"];
                                            materialDetail.Material_IdentifiedStockTypeCode1 = itemMaterialDetail["IdentifiedStockTypeCode1"].ToString();
                                            materialDetail.Material_IdentifiedStockTypeCode1Text = itemMaterialDetail["IdentifiedStockTypeCode1Text"].ToString();

                                            materialDetail.Material_IdentifiedStockPartyID = itemMaterialDetail["IdentifiedStockPartyID"].ToString();
                                            materialDetail.MaterialQuantity_ObjectID = itemMaterialDetail["MaterialQuantity_ObjectID"].ToString();
                                            materialDetail.MaterialQuantity_ParentObjectID = itemMaterialDetail["MaterialQuantity_ParentObjectID"].ToString();
                                            materialDetail.MaterialQuantity_Quantity = (decimal)itemMaterialDetail["MaterialQuantity_Quantity"];

                                            // Using DbContext from ByDSync class
                                            // to add new DeliveryNoteMaterialDetail
                                            // into localDb
                                            this.taxcontext.DeliveryNoteMaterialDetail.Add(materialDetail);
                                            Task<int> processTask2 = DataProcessing.processDeliveryNoteItem(taxcontext, materialDetail, deliverynoteitem, ChangeDate);
                                            processTask2.Wait();
                                        }
                                    }
                                    taxcontext.DeliveryNoteItem.Add(deliverynoteitem);

                                }

                                taxcontext.DeliveryNote.Add(deliverynote);
                                Task<int> processTask = DataProcessing.processDeliveryNote(taxcontext, deliverynote);
                                processTask.Wait();
                                incNumber++;
                            }
                        }
                        skip += top;
                    }
                    taxcontext.SaveChanges();
                }

                cntData = incNumber != 0 ? $"{incNumber} note(s) updated." : "Data already in database";
            }

            return cntData;
        }

        public string? getCustomerEmail(HttpClient client, Parameters param, Utils utils, string ObjectID)
        {
            string? email = "";

            string endpointAddress = param.uriAPI["EmailCustomer"] + String.Format("&$filter=ParentObjectID eq '{0}'", ObjectID);

            var responseCustomer = client.GetAsync(endpointAddress);
            responseCustomer.Wait();

            var resultCustomer = responseCustomer.Result;
            string? jsonRawCustomer;
            JArray? jsonArrayCustomer = null;

            if (resultCustomer.IsSuccessStatusCode)
            {
                var messageResponseSupplier = resultCustomer.Content.ReadAsStringAsync();
                messageResponseSupplier.Wait();

                jsonRawCustomer = messageResponseSupplier.Result;
                jsonArrayCustomer = utils.parseJson(jsonRawCustomer);
            }

            if (jsonArrayCustomer?.Count > 0)
            {
                email = jsonArrayCustomer?.First()?.Value<JToken>("URI")?.ToString() ?? "Empty";
            }
            return email;

        }

        public async Task getUOMfromSAP2()
        {
            // Get param
            Parameters param = new Parameters();

            // Create HttpClient
            HttpClient client = new HttpClient();
            byte[] byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            // Dispose param object
            param = null;

            string uriTarget = "https://my432668.businessbydesign.cloud.sap/sap/byd" +
                               "/odata/cust/v1/khcustomerinvoice" +
                               "/ItemMainPriceMeasureUnitCodeCollection?$format=json";

            Task<HttpResponseMessage> responseMessage = client.GetAsync(uriTarget);
            responseMessage.Wait();

            HttpResponseMessage re = responseMessage.Result;
            if (!re.IsSuccessStatusCode)
            {

                throw new Exception("Failed Fethcing SAP : Unit of Measurement Data. \nCheck Internet Cnnection.");

            }

            Task<string> j = re.Content.ReadAsStringAsync();
            j.Wait();
            string jsonRaw = j.Result;
            JArray? jsonEnumerableData = ((JArray)JObject.Parse(jsonRaw)["d"]["results"]) ?? new JArray();

            // Now handle database operations with a valid context instance.
            foreach (JObject UOMEntry in jsonEnumerableData)
            {
                //uomMapping nMap = this.taxcontext.uomMapping
                //                    .FirstOrDefault(c => UOMEntry.Value<JToken>("Code")?.ToString() == c.SAP_UOM);

                uomMapping nMap = null;

                if (nMap != null)
                {
                    nMap.SAP_UOM = (UOMEntry.Value<JToken>("Code") ?? "ERROR - SAP_UOM" + DateTime.Now).ToString();
                    nMap.SAP_Description = (UOMEntry.Value<JToken>("Description") ?? "ERROR - DESC -" + DateTime.Now).ToString();
                    nMap.USER_UOM = (UOMEntry.Value<JToken>("Code") ?? "ERROR - SAP_UOM" + DateTime.Now).ToString();

                    this.taxcontext.uomMapping.Update(nMap);
                }
                else
                {
                    nMap = new uomMapping
                    {
                        SAP_UOM = (UOMEntry.Value<JToken>("Code") ?? "ERROR - SAP_UOM" + DateTime.Now).ToString(),
                        SAP_Description = (UOMEntry.Value<JToken>("Description") ?? "ERROR - DESC -" + DateTime.Now).ToString(),
                        USER_UOM = (UOMEntry.Value<JToken>("Code") ?? "ERROR - SAP_UOM" + DateTime.Now).ToString()
                    };
                    this.taxcontext.uomMapping.Add(nMap);
                }
            }

            // Ensure changes are saved after processing all data
            taxcontext.SaveChanges();

            client.Dispose();
        }
        

        public string EditInvoice(string note, string itemnote, string invid, string sig, string bank, string term)
        {
            string cntdata = "";

            var existingP_Invoice = taxcontext.P_InvoiceContext.SingleOrDefault(c => c.InvoiceID == invid);
            var getSig = taxcontext.Signature.FirstOrDefault(c => c.Signature_Type == "Invoice");
            var getTermName = taxcontext.TermHdContext.FirstOrDefault(a => a.TermCode == term);

            existingP_Invoice.Note = note;
            existingP_Invoice.ItemNote = itemnote;
            existingP_Invoice.Signature = sig;
            existingP_Invoice.Remit = bank;
            existingP_Invoice.TermCode = term;
            existingP_Invoice.TermName = getTermName.TermName;
            existingP_Invoice.DueDateCalc = DataProcessing.calculateDueDate(DataProcessing._connectionString,existingP_Invoice.InvoiceDate.Value, term);

            this.taxcontext.P_InvoiceContext.Update(existingP_Invoice);

            taxcontext.SaveChanges();

            cntdata = "Data Updated";

            return cntdata;
        }

        public void UpdateInvoicePrint(string invid) {
            var existingP_Invoice = taxcontext.P_InvoiceContext.SingleOrDefault(c => c.InvoiceID == invid);

            existingP_Invoice.fgPrint = existingP_Invoice.fgPrint + 1;

            this.taxcontext.P_InvoiceContext.Update(existingP_Invoice);

            taxcontext.SaveChanges();


        }

        public string getPNLReportData_SAPReport_Interval(int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYear) {
            string startingMonthName = new DateTime(2010, fiscalPeriodStart, 1).ToString("MMM");
            string endingMonthName = new DateTime(2010, fiscalPeriodEnd, 1).ToString("MMM");

            bool isValid = true;

            isValid = isValid && fiscalPeriodStart > 0;
            isValid = isValid && fiscalPeriodEnd <= 12;
            isValid = isValid && fiscalYear > 0;

            if ((fiscalPeriodEnd == fiscalPeriodStart) && isValid)
            {
                this.getPNLReportData_SAPTReport(fiscalPeriodEnd, fiscalYear);
                string result = "Success fetching data for " + startingMonthName + " " + fiscalYear;
                return result;
            }
            else if ((fiscalPeriodStart > fiscalPeriodEnd) && isValid)
            {
                return "Failed";
            }
            else if (isValid){
                int start = fiscalPeriodStart;

                while (start <= fiscalPeriodEnd) {
                    this.getPNLReportData_SAPTReport(start, fiscalYear);
                    start++;
                }
                string result = "Success fetching data from " 
                              + startingMonthName 
                              + " - " 
                              + endingMonthName 
                              + " " + fiscalYear;
                return result  ;
            
            }
            
            return "Failed fetching cause invalid input";
        }

        public string getPNLReportData_SAPTReport(int fiscalPeriod, int fiscalYear, int retry = 3){
            

            // Month fiscalPeriod 
            // Year  fiscalYear

            int updateCounter = 0;
            int addCounter = 0;

            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string PNLReport_URI = param.uriAPI["PNLReportURI"];
            string PNLAdmin_URI = param.uriAPI["PNLReportAdminURI"];
            using (HttpClient client = new HttpClient()) {
                
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);


                // 
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;


                DateTime syncTime = DateTime.Now;
                while (more2Fetch) {
                    
                    string currApiTarget = String.Format(PNLReport_URI, fiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;
                    
                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode)) {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries ++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;

                    foreach (JObject entryData in jsonEnumerableData) {
                        bool isValidInPNL = true;

                        int jsonFiscalPeriod = entryData.Value<int?>("CFISCPER") ?? default;

                        string closingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal currencyAmount = entryData.Value<decimal?>("KCAMOUNT_CURRCOMP") ?? default;
                        string currencyCode = entryData.Value<string?>("RCAMOUNT_CURRCOMP") ?? default;
                        
                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;


                        isValidInPNL = isValidInPNL && (GLCode.StartsWith("4") || GLCode.StartsWith("3"));
                        isValidInPNL = isValidInPNL && !(GLCode.StartsWith("42"));
                        
                        bool isInDB = this.taxcontext.PNLReportContext.Any(pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                                                &&    pnl.FiscalYear == fiscalYear
                                                                                &&    pnl.GLCode.Equals(GLCode)
                                                                                &&    pnl.closingStep.Equals(closingStep));

                        bool isInMem = this.taxcontext.PNLReportContext.Local.Any(pnl =>  pnl.FiscalPeriod == jsonFiscalPeriod
                                                                                    &&    pnl.FiscalYear == fiscalYear
                                                                                    &&    pnl.GLCode.Equals(GLCode)
                                                                                    &&    pnl.closingStep.Equals(closingStep));

                        bool isSkip = GLCode.Equals("0PLRESULT");
                        if ((isInDB || isInMem) && isValidInPNL) {
                            bool isUpdate = false;
                            // Update
                            PNLReportData existingEntry = null;
                            
                            if (isInDB) {
                                existingEntry = this.taxcontext.PNLReportContext
                                                    .SingleOrDefault<PNLReportData>(pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                                                     &&    pnl.FiscalYear == fiscalYear
                                                                                     &&    pnl.GLCode.Equals(GLCode)
                                                                                     &&    pnl.closingStep.Equals(closingStep));
                                isUpdate = true;
                            } else {
                                existingEntry = this.taxcontext.PNLReportContext.Local
                                                    .SingleOrDefault<PNLReportData>(pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                                                     &&    pnl.FiscalYear == fiscalYear
                                                                                     &&    pnl.GLCode.Equals(GLCode)
                                                                                     &&    pnl.closingStep.Equals(closingStep));
                                isUpdate = true;
                            }

                            if (isUpdate) {
                                
                                existingEntry.FiscalYear = fiscalYear;
                                existingEntry.FiscalPeriod = jsonFiscalPeriod;

                                existingEntry.closingStep = closingStep;

                                existingEntry.currencyAmount = currencyAmount;
                                existingEntry.currencyCode = currencyCode;

                                existingEntry.GLText = GLText;
                                existingEntry.GLCode = GLCode;
                                
                                existingEntry.SyncTime = syncTime;
                                if (!isSkip) {
                                    this.taxcontext.Update<PNLReportData>(existingEntry);
                                    updateCounter++;
                                }       
                            }

                        } 
                        else if (!(isInDB || isInMem) && isValidInPNL) 
                        {
                            // Add
                            PNLReportData newReportEntry = new PNLReportData();

                            newReportEntry.FiscalYear = fiscalYear;
                            newReportEntry.FiscalPeriod = jsonFiscalPeriod;

                            newReportEntry.closingStep = closingStep;

                            newReportEntry.currencyAmount = currencyAmount;
                            newReportEntry.currencyCode = currencyCode;

                            newReportEntry.GLText = GLText;
                            newReportEntry.GLCode = GLCode;
                            
                            newReportEntry.SyncTime = syncTime;

                            // safety measure
                            bool s1 = this.taxcontext.PNLReportContext.Any(pnl => pnl.FiscalPeriod == newReportEntry.FiscalPeriod
                                                                                    &&    pnl.FiscalYear == newReportEntry.FiscalYear 
                                                                                    &&    pnl.GLCode.Equals(newReportEntry.GLCode)
                                                                                    &&    pnl.closingStep.Equals(closingStep));

                            bool s2 = this.taxcontext.PNLReportContext.Local.Any(pnl => pnl.FiscalPeriod == newReportEntry.FiscalPeriod
                                                                                        &&    pnl.FiscalYear == newReportEntry.FiscalYear 
                                                                                        &&    pnl.GLCode.Equals(newReportEntry.GLCode)
                                                                                        &&    pnl.closingStep.Equals(closingStep));

                            if (!s1 && !s2 && !isSkip) {
                                this.taxcontext.Add<PNLReportData>(newReportEntry);
                                addCounter++;
                            }
                        }


                    }


                    // Skip amount
                    skipAmount = skipAmount + skipStep;
                    
                }





                // RESET for picking up using G/L Item
                // FOR Administration Expense
                more2Fetch = true;
                skipAmount = 0;

                // Need to Buffer this
                // Contain aggregation from MERAK Administration Expense
                PNLCoaMaster actualCOA = this.taxcontext.PNLCoaContext.SingleOrDefault<PNLCoaMaster>(pcm => pcm.GLCode.Equals("451150"));
                PNLReportData actualFOH = new PNLReportData();

                actualFOH.FiscalPeriod = fiscalPeriod;
                actualFOH.FiscalYear = fiscalYear;

                // SETOFBOOKS -> USD by Default
                actualFOH.currencyCode = "USD";
                actualFOH.currencyAmount = 0;

                actualFOH.closingStep = "Calculated";
                actualFOH.GLCode = actualCOA == null ? "451150" : actualCOA.GLCode ;
                actualFOH.GLText = actualCOA == null ? "Actual Cost FOH" : actualCOA.GLText;


                actualFOH.Note = "Aggreation from Administration COA FiscalPer: " + fiscalPeriod + ", FiscalYear: " + fiscalYear;
                actualFOH.SyncTime = (DateTime?) syncTime;

                // List containing PNLReportData
                // FROM JKT (startwith '1' in Cost Center ID)
                List<PNLReportData> arrayAdminGL = new List<PNLReportData>();

                while (more2Fetch) {
                    string formatedFiscalPeriod = fiscalPeriod < 10 ? "0" + fiscalPeriod.ToString()
                                                                    : fiscalPeriod.ToString();

                    string currApiTarget = String.Format(PNLAdmin_URI, formatedFiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;
                    

                    // SCRUTINY
                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode)) {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries ++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;

                    foreach (JObject entryData in jsonEnumerableData) {
                        // Data 
                        int jsonFiscalPeriod = fiscalPeriod;

                        string closingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal currencyAmount = entryData.Value<decimal?>("KCBALANCE_CURRCOMP") ?? default;
                        string currencyCode = entryData.Value<string?>("UCBALANCE_CURRCOMP") ?? default;

                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;

                        string costCenterID = entryData.Value<string?>("CCOST_CTR_UUID") ?? default;


                        bool isJKT = costCenterID.StartsWith('1');

                        // Filter More strict only in MRK
                        if (!isJKT)
                        {
                            // Aggregation Operation
                            actualFOH.currencyAmount += currencyAmount;
                        }
                        else { 
                            // If Already in List<> --> then aggregate
                            // Else new Entry
                            bool isInList = arrayAdminGL.Any<PNLReportData>(prd => prd.GLCode.Equals(GLCode)
                                                                                && prd.closingStep.Equals(closingStep));

                            if (isInList)
                            {
                                PNLReportData inList = arrayAdminGL.Single<PNLReportData>(prd => prd.GLCode.Equals(GLCode)
                                                                                              && prd.closingStep.Equals(closingStep));

                                inList.currencyAmount += currencyAmount;
                            }
                            else {
                                // Add
                                PNLReportData newReportEntry = new PNLReportData();

                                newReportEntry.FiscalYear = fiscalYear;
                                newReportEntry.FiscalPeriod = jsonFiscalPeriod;

                                newReportEntry.closingStep = closingStep;

                                newReportEntry.currencyAmount = currencyAmount;
                                newReportEntry.currencyCode = currencyCode;

                                newReportEntry.GLText = GLText;
                                newReportEntry.GLCode = GLCode;

                                newReportEntry.SyncTime = syncTime;

                                arrayAdminGL.Add(newReportEntry);
                            }


                        }

                    
                    }


                    // Skip amount
                    skipAmount = skipAmount + skipStep;
                }


                // Eval each Entry and Actual FOH
                // safety measure for FOH
                bool inDBFOH = this.taxcontext.PNLReportContext.Any(pnl => pnl.FiscalPeriod == actualFOH.FiscalPeriod
                                                                        && pnl.FiscalYear == actualFOH.FiscalYear
                                                                        && pnl.GLCode.Equals(actualFOH.GLCode)
                                                                        && pnl.closingStep.Equals(actualFOH.closingStep));

                bool inMemFOH = this.taxcontext.PNLReportContext.Local.Any(pnl => pnl.FiscalPeriod == actualFOH.FiscalPeriod
                                                                            && pnl.FiscalYear == actualFOH.FiscalYear
                                                                            && pnl.GLCode.Equals(actualFOH.GLCode)
                                                                            && pnl.closingStep.Equals(actualFOH.closingStep));

                //  inDB        | inMEM     | (!inDB || !inMem)     | (!inDB && !inMem)
                //      T       |   T       |   F                   |       T  
                //      T       |   F       |   T                   |       
                //      F       |   T       |   T
                //      F       |   F       |   T
                //
                if (!inDBFOH)
                {
                    // ADD
                    this.taxcontext.Add<PNLReportData>(actualFOH);
                    addCounter++;
                }
                else if  (inDBFOH) {
                    // Update Scenario
                    // inDBFOH = true  && inMemFOH = false ---- > Update
                    // inDBFOH = true  && inMemFOH = true  ---- > skip
                    
                    PNLReportData existingFOH = this.taxcontext.PNLReportContext.Single(pnl => pnl.FiscalPeriod == actualFOH.FiscalPeriod
                                                                                             && pnl.FiscalYear == actualFOH.FiscalYear
                                                                                             && pnl.GLCode.Equals(actualFOH.GLCode)
                                                                                             && pnl.closingStep.Equals(actualFOH.closingStep));

                    existingFOH.FiscalYear = actualFOH.FiscalYear;
                    existingFOH.FiscalPeriod = actualFOH.FiscalPeriod;

                    existingFOH.closingStep = actualFOH.closingStep;

                    existingFOH.currencyAmount = actualFOH.currencyAmount;
                    existingFOH.currencyCode = actualFOH.currencyCode;

                    existingFOH.GLText = actualFOH.GLText;
                    existingFOH.GLCode = actualFOH.GLCode;

                    existingFOH.SyncTime = syncTime;

                    this.taxcontext.Update<PNLReportData>(existingFOH);
                    updateCounter++;
                }

                foreach (PNLReportData adminEntry in arrayAdminGL) {
                    bool inDB = this.taxcontext.PNLReportContext.Any(pnl => pnl.FiscalPeriod == adminEntry.FiscalPeriod
                                                        && pnl.FiscalYear == adminEntry.FiscalYear
                                                        && pnl.GLCode.Equals(adminEntry.GLCode)
                                                        && pnl.closingStep.Equals(adminEntry.closingStep));

                    bool inMem = this.taxcontext.PNLReportContext.Local.Any(pnl => pnl.FiscalPeriod == adminEntry.FiscalPeriod
                                                                                && pnl.FiscalYear == adminEntry.FiscalYear
                                                                                && pnl.GLCode.Equals(adminEntry.GLCode)
                                                                                && pnl.closingStep.Equals(adminEntry.closingStep));

                    if (!inDB)
                    {
                        // ADD
                        this.taxcontext.Add<PNLReportData>(adminEntry);
                        addCounter++;
                    }
                    else if (inDB)
                    {
                        // Update Scenario
                        // inDB = true  && inMem = false ---- > Update
                        // inDB = true  && inMem = true  ---- > skip

                        PNLReportData existingEntry = this.taxcontext.PNLReportContext.Single(pnl => pnl.FiscalPeriod == adminEntry.FiscalPeriod
                                                                                                 && pnl.FiscalYear == adminEntry.FiscalYear
                                                                                                 && pnl.GLCode.Equals(adminEntry.GLCode)
                                                                                                 && pnl.closingStep.Equals(adminEntry.closingStep));

                        existingEntry.FiscalYear = adminEntry.FiscalYear;
                        existingEntry.FiscalPeriod = adminEntry.FiscalPeriod;

                        existingEntry.closingStep = adminEntry.closingStep;

                        existingEntry.currencyAmount = adminEntry.currencyAmount;
                        existingEntry.currencyCode = adminEntry.currencyCode;

                        existingEntry.GLText = adminEntry.GLText;
                        existingEntry.GLCode = adminEntry.GLCode;

                        existingEntry.SyncTime = syncTime;

                        this.taxcontext.Update<PNLReportData>(existingEntry);
                        updateCounter++;
                    }



                }

            }

            this.taxcontext.SaveChanges();


            string reutValue = "";
            
            if ((addCounter + updateCounter) == 0) {
                reutValue = "Data Already in Database.";
            } else {
                string a = String.Concat(addCounter.ToString(), " new Data(s) added");
                string u = String.Concat(updateCounter.ToString(), " Data(s) updated");

                if  (addCounter > 0 && updateCounter > 0) {
                    reutValue = a +", "+ u + ".";
                } else {
                    if (addCounter > 0) {
                        reutValue = a + ".";
                    } else {
                        reutValue = u + ".";
                    }

                }

            }


            return reutValue;
        }

        public string getAdminExpenseData_SAPReport_Interval(int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYear) {
            
            string startingMonthName = new DateTime(2010, fiscalPeriodStart, 1).ToString("MMM");
            string endingMonthName = new DateTime(2010, fiscalPeriodEnd, 1).ToString("MMM");

            bool isValid = true;

            isValid = isValid && fiscalPeriodStart > 0;
            isValid = isValid && fiscalPeriodEnd <= 12;
            isValid = isValid && fiscalYear > 0;

            if ((fiscalPeriodEnd == fiscalPeriodStart) && isValid)
            {
                this.getAdminExpenseData_SAPReport(fiscalPeriodEnd, fiscalYear);
                string result = "Success fetching data for " + startingMonthName + " " + fiscalYear;
                return result;
            }
            else if ((fiscalPeriodStart > fiscalPeriodEnd) && isValid)
            {
                return "Failed : Starting Month > Ending Month";
            }
            else if (isValid){
                int start = fiscalPeriodStart;

                while (start <= fiscalPeriodEnd) {
                    this.getAdminExpenseData_SAPReport(start, fiscalYear);
                    start++;
                }
                string result = "Success fetching data from " 
                              + startingMonthName 
                              + " - " 
                              + endingMonthName 
                              + " " + fiscalYear;
                return result  ;
            
            }
            
            return "Failed :  Invalid input";

        }
        public string getAdminExpenseData_SAPReport(int fiscalPeriod,  int fiscalYear, int retry = 3) {
            // Month fiscalPeriod 
            // Year  fiscalYear

            int updateCounter = 0;
            int addCounter = 0;

            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string Admin_URI = param.uriAPI["PNLReportAdminURI"];

            // Container
            List<AdminReportData> arrayAdminGL = new List<AdminReportData>();
            
            // Get Data From API
            using (HttpClient client = new HttpClient()) {
                
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);


                // 
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;


                DateTime syncTime = DateTime.Now;
                while (more2Fetch) {
                    
                    string currApiTarget = String.Format(Admin_URI, fiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;
                    
                    int tries = 1;
                    // Retry 3x

                    while ((tries <= retry) && (!result.IsSuccessStatusCode)) {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries ++;
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;

                    foreach (JObject entryData in jsonEnumerableData) {
                        // Data 
                        int jsonFiscalPeriod = fiscalPeriod;

                        string closingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal currencyAmount = entryData.Value<decimal?>("KCBALANCE_CURRCOMP") ?? default;
                        string currencyCode = entryData.Value<string?>("UCBALANCE_CURRCOMP") ?? default;

                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;

                        string costCenterID = entryData.Value<string?>("CCOST_CTR_UUID") ?? default;

                        string profitCenter = entryData.Value<string?>("C1COST_CTR_UUIDsPROFITCTR") ?? default;

                        bool isJKT = costCenterID.StartsWith('1');


                        //string CostCenter = isJKT ? "JKT" : "MRK";
                        string CostCenter = profitCenter.Equals("JKT") ? "JKT" : "MRK";


                            // If Already in List<> --> then aggregate
                            // Else new Entry
                        bool isInList = arrayAdminGL.Any<AdminReportData>(prd => prd.GLCode.Equals(GLCode)
                                                                              && prd.closingStep.Equals(closingStep)
                                                                              && prd.CostCenter.Equals(CostCenter)
                                                                              && prd.FiscalPeriod == jsonFiscalPeriod
                                                                              && prd.FiscalYear == fiscalYear);

                        if (isInList)
                        {
                            AdminReportData inList = arrayAdminGL.Single<AdminReportData>(prd => prd.GLCode.Equals(GLCode)
                                                                                              && prd.closingStep.Equals(closingStep)
                                                                                              && prd.CostCenter.Equals(CostCenter)
                                                                                              && prd.FiscalPeriod == jsonFiscalPeriod
                                                                                              && prd.FiscalYear == fiscalYear);

                            inList.currencyAmount += currencyAmount;
                        }
                        else {
                            // Add
                            AdminReportData newReportEntry = new AdminReportData();

                            newReportEntry.FiscalYear = fiscalYear;
                            newReportEntry.FiscalPeriod = jsonFiscalPeriod;

                            newReportEntry.closingStep = closingStep;

                            newReportEntry.currencyAmount = currencyAmount;
                            newReportEntry.currencyCode = currencyCode;

                            newReportEntry.GLText = GLText;
                            newReportEntry.GLCode = GLCode;
                            
                            newReportEntry.CostCenter = CostCenter;

                            newReportEntry.SyncTime = syncTime;
                            arrayAdminGL.Add(newReportEntry);
                        }

                    }


                    // Skip amount
                    skipAmount = skipAmount + skipStep;
                }
                

            }
            
            
            //  Process the data now
            foreach(AdminReportData AdminGL in arrayAdminGL) {
                
                bool isInDB = this.taxcontext.AdminReportDataContext
                        .Any<AdminReportData>(prd => prd.GLCode.Equals(AdminGL.GLCode)
                                                  && prd.closingStep.Equals(AdminGL.closingStep)
                                                  && prd.CostCenter.Equals(AdminGL.CostCenter)
                                                  && prd.FiscalPeriod == AdminGL.FiscalPeriod
                                                  && prd.FiscalYear == AdminGL.FiscalYear);

                // Add Or Update 
                // Logic
                if (!isInDB) {
                    //  Add 
                    this.taxcontext.Add<AdminReportData>(AdminGL);
                    addCounter++;
                } else {
                    // UPDATE 
                    AdminReportData existingEntry = this.taxcontext.AdminReportDataContext
                        .Single<AdminReportData>(prd => prd.GLCode.Equals(AdminGL.GLCode)
                                                     && prd.closingStep.Equals(AdminGL.closingStep)
                                                     && prd.CostCenter.Equals(AdminGL.CostCenter)
                                                     && prd.FiscalPeriod == AdminGL.FiscalPeriod
                                                     && prd.FiscalYear == AdminGL.FiscalYear);

                    if (existingEntry.SyncTime != AdminGL.SyncTime) {
                        

                        existingEntry.FiscalYear = AdminGL.FiscalYear;
                        existingEntry.FiscalPeriod = AdminGL.FiscalPeriod;

                        existingEntry.closingStep = AdminGL.closingStep;

                        existingEntry.currencyAmount = AdminGL.currencyAmount;
                        existingEntry.currencyCode = AdminGL.currencyCode;

                        existingEntry.GLText = AdminGL.GLText;
                        existingEntry.GLCode = AdminGL.GLCode;

                        existingEntry.SyncTime = AdminGL.SyncTime;
                        
                        this.taxcontext.Update<AdminReportData>(existingEntry);
                        updateCounter++;
                    }

                }


            }

            
            this.taxcontext.SaveChanges();


            return "Success : Fetching Data";



        }
        public string checkAdminExpenseData_SAPReport(int fiscalPeriod, int fiscalYear, int retry = 3)
        {
            // Month fiscalPeriod 
            // Year  fiscalYear

            //check if period lock or period hasn't been generate
            PeriodLock? islock = this.taxcontext.PeriodLockContext.FirstOrDefault(a => a.FiscalPeriod == fiscalPeriod && a.FiscalYear == fiscalYear) ?? null;
            if (islock.isLock == "y" || islock.isLock == null)
            {
                return "success";
            }

            int updateCounter = 0;
            int addCounter = 0;

            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string Admin_URI = param.uriAPI["PNLReportAdminURI"];

            // Container
            List<AdminReportData> arrayAdminGL = new List<AdminReportData>();

            // Get Data From API
            using (HttpClient client = new HttpClient())
            {

                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);


                // 
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;


                DateTime syncTime = DateTime.Now;
                while (more2Fetch)
                {

                    string currApiTarget = String.Format(Admin_URI, fiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;

                    int tries = 1;
                    // Retry 3x

                    while ((tries <= retry) && (!result.IsSuccessStatusCode))
                    {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries++;
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;

                    foreach (JObject entryData in jsonEnumerableData)
                    {
                        // Data 
                        int jsonFiscalPeriod = fiscalPeriod;

                        string closingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal currencyAmount = entryData.Value<decimal?>("KCBALANCE_CURRCOMP") ?? default;
                        string currencyCode = entryData.Value<string?>("UCBALANCE_CURRCOMP") ?? default;

                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;

                        string costCenterID = entryData.Value<string?>("CCOST_CTR_UUID") ?? default;

                        string profitCenter = entryData.Value<string?>("C1COST_CTR_UUIDsPROFITCTR") ?? default;

                        bool isJKT = costCenterID.StartsWith('1');


                        //string CostCenter = isJKT ? "JKT" : "MRK";
                        string CostCenter = profitCenter.Equals("JKT") ? "JKT" : "MRK";


                        // If Already in List<> --> then aggregate
                        // Else new Entry
                        bool isInList = arrayAdminGL.Any<AdminReportData>(prd => prd.GLCode.Equals(GLCode)
                                                                              && prd.closingStep.Equals(closingStep)
                                                                              && prd.CostCenter.Equals(CostCenter)
                                                                              && prd.FiscalPeriod == jsonFiscalPeriod
                                                                              && prd.FiscalYear == fiscalYear);

                        if (isInList)
                        {
                            AdminReportData inList = arrayAdminGL.Single<AdminReportData>(prd => prd.GLCode.Equals(GLCode)
                                                                                              && prd.closingStep.Equals(closingStep)
                                                                                              && prd.CostCenter.Equals(CostCenter)
                                                                                              && prd.FiscalPeriod == jsonFiscalPeriod
                                                                                              && prd.FiscalYear == fiscalYear);

                            inList.currencyAmount += currencyAmount;
                        }
                        else
                        {
                            // Add
                            AdminReportData newReportEntry = new AdminReportData();

                            newReportEntry.FiscalYear = fiscalYear;
                            newReportEntry.FiscalPeriod = jsonFiscalPeriod;

                            newReportEntry.closingStep = closingStep;

                            newReportEntry.currencyAmount = currencyAmount;
                            newReportEntry.currencyCode = currencyCode;

                            newReportEntry.GLText = GLText;
                            newReportEntry.GLCode = GLCode;

                            newReportEntry.CostCenter = CostCenter;

                            newReportEntry.SyncTime = syncTime;
                            arrayAdminGL.Add(newReportEntry);
                        }

                    }


                    // Skip amount
                    skipAmount = skipAmount + skipStep;
                }


            }


            //  Check the data now
            foreach (AdminReportData AdminGL in arrayAdminGL)
            {

                bool isInDB = this.taxcontext.AdminReportDataContext
                        .Any<AdminReportData>(prd => prd.GLCode.Equals(AdminGL.GLCode)
                                                  && prd.closingStep.Equals(AdminGL.closingStep)
                                                  && prd.CostCenter.Equals(AdminGL.CostCenter)
                                                  && prd.FiscalPeriod == AdminGL.FiscalPeriod
                                                  && prd.currencyAmount == AdminGL.currencyAmount
                                                  && prd.FiscalYear == AdminGL.FiscalYear);

                // Logic
                // If Data is not in database
                if (!isInDB)
                {
                    //  return check string
                    return "Data Period : " + AdminGL.FiscalPeriod + " Year : " + AdminGL.FiscalYear + 
                           " For GL Code : " + AdminGL.GLCode + " Text : " + AdminGL.GLText + 
                           " is difference. Please Get Data Again.";
                }
            }

            return "success";

        }
        public string checkAdminExpenseData_SAPReport_Interval(int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYear)
        {

            string startingMonthName = new DateTime(2010, fiscalPeriodStart, 1).ToString("MMM");
            string endingMonthName = new DateTime(2010, fiscalPeriodEnd, 1).ToString("MMM");

            bool isValid = true;

            isValid = isValid && fiscalPeriodStart > 0;
            isValid = isValid && fiscalPeriodEnd <= 12;
            isValid = isValid && fiscalYear > 0;

            if ((fiscalPeriodEnd == fiscalPeriodStart) && isValid)
            {
                string result = this.checkAdminExpenseData_SAPReport(fiscalPeriodEnd, fiscalYear);
                return result;
            }
            else if ((fiscalPeriodStart > fiscalPeriodEnd) && isValid)
            {
                return "Failed : Starting Month > Ending Month";
            }
            else if (isValid)
            {
                int start = fiscalPeriodStart;
                string result = "success";

                while (start <= fiscalPeriodEnd && result == "success")
                {
                    result = this.checkAdminExpenseData_SAPReport(start, fiscalYear);
                    start++;
                }

                return result;

            }

            return "Failed :  Invalid input";

        }

        public string checkRawMaterialReportData_SAPReport(int fiscalPeriod, int fiscalYear, int retry = 3)
        {
            
            int updateCounter = 0;
            int addCounter = 0;

            //check if period lock or period hasn't been generate
            PeriodLock? islock = this.taxcontext.PeriodLockContext.FirstOrDefault(a => a.FiscalPeriod == fiscalPeriod && a.FiscalYear == fiscalYear) ?? null;
            if (islock.isLock == "y" || islock.isLock == null)
            {
                return "success";
            }

            List<Report.Models.RawMaterialReportData> DBRawMaterial = this.taxcontext.RawMaterialReportDataContext.Where(a => a.FiscalPeriod == fiscalPeriod && a.FiscalYear == fiscalYear).ToList();

            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string RawMatReportURI = param.uriAPI["RawMatReportURI"];
            //string fixRawMaterial = param.uriAPI["FixRM_FG_URI"];
            using (HttpClient client = new HttpClient())
            {

                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);


                // 
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;


                DateTime syncTime = DateTime.Now;
                while (more2Fetch)
                {
                    string formatedFiscalACCPeriod = fiscalPeriod < 10 ? "0" + fiscalPeriod.ToString()
                                                                        : fiscalPeriod.ToString();
                    formatedFiscalACCPeriod += fiscalYear.ToString();
                    string currApiTarget = String.Format(RawMatReportURI, formatedFiscalACCPeriod, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;

                    int tries = 1;
                    // Retry 3x

                    while ((tries <= retry) && (!result.IsSuccessStatusCode))
                    {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries++;
                    }


                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;


                    foreach (JObject entryData in jsonEnumerableData)
                    {
                        // Data 
                        int jsonFiscalPeriod = fiscalPeriod;
                        int jsonFiscalYear = fiscalYear;

                        string transactionTypeCode = entryData.Value<string?>("CACCBTT") ?? default;
                        string transactionTypeText = entryData.Value<string?>("TACCBTT") ?? default;


                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;

                        string MaterialCode = entryData.Value<string?>("CMATERIAL") ?? default;
                        string MaterialText = entryData.Value<string?>("TMATERIAL") ?? default;

                        decimal Opening_QTY = entryData.Value<decimal?>("KCOPEN_QTY") ?? default;
                        decimal Opening_AMT = entryData.Value<decimal?>("KCOPEN_AMT") ?? default;

                        decimal InBalance_QTY = entryData.Value<decimal?>("KCIN_QTY") ?? default;
                        decimal InBalance_AMT = entryData.Value<decimal?>("KCIN_AMT") ?? default;

                        decimal OutBalance_QTY = entryData.Value<decimal?>("KCOUT_QTY") ?? default;
                        decimal OutBalance_AMT = entryData.Value<decimal?>("KCOUT_AMT") ?? default;

                        decimal End_QTY = entryData.Value<decimal?>("KCEND_QTY") ?? default;
                        decimal End_AMT = entryData.Value<decimal?>("KCEND_AMT") ?? default;

                        string currencyCode = entryData.Value<string?>("UCOPEN_AMT") ?? default;
                        string materialUOM = entryData.Value<string?>("UCOPEN_QTY") ?? default;

                        // //  301	Goods Receipt from Supplier					[ IN]
                        // if (transactionTypeCode.Equals("301"))
                        // {
                        //     (decimal? amount, decimal? qty) x = this.checkRawMaterialAndFinishedGoods(fiscalPeriod, fiscalYear, MaterialCode, transactionTypeCode, client, baseAPIFix: fixRawMaterial);

                        //     if (x.amount.HasValue)
                        //     {
                        //         InBalance_AMT = x.amount.GetValueOrDefault();
                        //     }

                        //     if (x.qty.HasValue)
                        //     {
                        //         InBalance_QTY = x.qty.GetValueOrDefault();
                        //     }
                        // }
                        // // 344	Goods Issue for Production					[OUT]
                        // // 345	Goods Issue for Consumption					[OUT]  --> GL Line Item Might be Emtpy
                        // //else if (transactionTypeCode.Equals("344") || transactionTypeCode.Equals("345"))
                        // else if (transactionTypeCode.Equals("344"))
                        // {
                        //     (decimal? amount, decimal? qty) x = this.checkRawMaterialAndFinishedGoods(fiscalPeriod, fiscalYear, MaterialCode, transactionTypeCode, client, baseAPIFix: fixRawMaterial);

                        //     if (x.amount.HasValue)
                        //     {
                        //         OutBalance_AMT = x.amount.GetValueOrDefault();
                        //     }

                        //     if (x.qty.HasValue)
                        //     {
                        //         OutBalance_QTY = x.qty.GetValueOrDefault();
                        //     }
                        // }


                        //bool isInDB = this.taxcontext.RawMaterialReportDataContext.Any(rmt => rmt.FiscalPeriod == jsonFiscalPeriod
                        //                                                                && rmt.FiscalYear == fiscalYear
                        //                                                                && rmt.materialCode.Equals(MaterialCode)
                        //                                                                && rmt.transactionTypeCode.Equals(transactionTypeCode)
                        //                                                                && !rmt.GLCode.Equals("Manual_Adjustment"));

                        bool isInDB1 = DBRawMaterial.Any(a => a.FiscalPeriod == jsonFiscalPeriod
                                                         && a.FiscalYear == fiscalYear
                                                         && a.materialCode.Equals(MaterialCode)
                                                         && a.transactionTypeCode.Equals(transactionTypeCode)
                                                         && !a.GLCode.Equals("Manual_Adjustment")
                                                         && a.OpeningBalance_Amount == Opening_AMT
                                                         && a.OpeningBalance_QTY == Opening_QTY
                                                         && a.InBalance_Amount == InBalance_AMT
                                                         && a.InBalance_QTY == InBalance_QTY
                                                         && a.OutBalance_Amount == OutBalance_AMT
                                                         && a.OutBalance_QTY == OutBalance_QTY
                                                         && a.EndingBalance_Amount == End_AMT
                                                         && a.EndingBalance_QTY == End_QTY);

                        //bool isInMem = this.taxcontext.RawMaterialReportDataContext.Local.Any(rmt => rmt.FiscalPeriod == jsonFiscalPeriod
                        //                                                                && rmt.FiscalYear == fiscalYear
                        //                                                                && rmt.materialCode.Equals(MaterialCode)
                        //                                                                && rmt.transactionTypeCode.Equals(transactionTypeCode)
                        //                                                                && !rmt.GLCode.Equals("Manual_Adjustment"));


                        if (!(isInDB1))
                        {
                            return "Fiscal Period : " + fiscalPeriod + "| Fiscal Year : " + fiscalYear + "| GL Code : " + GLCode + " | Material : " + MaterialText + " is different from SAP. Please get data again!";
                        }
                    }

                    skipAmount = skipAmount + skipStep;
                }
            }

            return "success";
        }

        public string checkRawMaterialReportData_SAPReport_Interval(int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYear, int fiscalYearEnd)
        {

            string startingMonthName = new DateTime(2010, fiscalPeriodStart, 1).ToString("MMM");
            string endingMonthName = new DateTime(2010, fiscalPeriodEnd, 1).ToString("MMM");

            bool isValid = true;

            isValid = isValid && fiscalPeriodStart > 0;
            isValid = isValid && fiscalPeriodEnd <= 12;
            isValid = isValid && fiscalYear > 0;

            if ((fiscalPeriodEnd == fiscalPeriodStart) && fiscalYear == fiscalYearEnd && isValid)
            {
                string result = this.checkRawMaterialReportData_SAPReport(fiscalPeriodEnd, fiscalYear);
                return result;
            }
            else if ((fiscalPeriodStart > fiscalPeriodEnd) && isValid)
            {
                return "Failed : Starting Month > Ending Month";
            }
            else if (isValid)
            {
                int start = fiscalPeriodStart;
                int startyear = fiscalYear;
                string logs = "success";

                if (fiscalYearEnd != 0 && fiscalYearEnd != null) { 
                    //Iteration in Year
                    while (startyear <= fiscalYearEnd && logs.Equals("success"))
                    {
                        //Iteration in Period
                        while (start <= 12 && logs.Equals("success") && ((startyear < fiscalYearEnd) || (startyear == fiscalYearEnd && start <= fiscalPeriodEnd)))
                        {
                            logs = this.checkRawMaterialReportData_SAPReport(start, startyear);
                            start++;
                        }

                        //reset period into first again after period iteration
                        start = 1;
                        //add year for new iteration
                        startyear += 1;
                    }

                    return logs;
                }
                else
                {
                    start = fiscalPeriodStart;
                    string result = "success";

                    while (start <= fiscalPeriodEnd && result == "success")
                    {
                        result = this.checkRawMaterialReportData_SAPReport(start, fiscalYear);
                        start++;
                    }

                    return result;
                }
            }

            return "Failed :  Invalid input";
        }


        public (decimal? amount, decimal? qty) checkRawMaterialAndFinishedGoods(int FiscalPeriod, int FiscalYear, string MaterialID, 
                                                    string BussinessTransaction, HttpClient ethClient, string baseAPIFix, int retry = 3) {



            (decimal? amount, decimal? qty) result = (amount: null, qty: null);
            string formatedFiscalPeriod = FiscalPeriod < 10 ? "0" + FiscalPeriod.ToString()
                                                            : FiscalPeriod.ToString();
            string formatedFiscalYear = FiscalYear.ToString();
            if (formatedFiscalYear.Length > 4)
            {
                formatedFiscalYear = formatedFiscalYear.Substring(formatedFiscalYear.Length - 4);
            }
            else if (formatedFiscalYear.Length < 4) {
                while (formatedFiscalYear.Length < 4) {
                    formatedFiscalYear = "0" + formatedFiscalYear;
                }
            }


            string currFixAPI = String.Format(baseAPIFix, formatedFiscalPeriod, formatedFiscalYear, MaterialID, BussinessTransaction);

            Task<HttpResponseMessage> responseTask = ethClient.GetAsync(currFixAPI);
            responseTask.Wait();

            HttpResponseMessage resultHttp = responseTask.Result;

            int tries = 1;
            // Retry 3x

            while ((tries <= retry) && (!resultHttp.IsSuccessStatusCode))
            {
                responseTask = ethClient.GetAsync(currFixAPI);
                responseTask.Wait();

                tries++;
            }


            if (!resultHttp.IsSuccessStatusCode)
            {
                throw new Exception("Failed to fetch data from OData service. For Data Fixing.");
            }

            Task<string> message = resultHttp.Content.ReadAsStringAsync();
            message.Wait();

            string jsonRaw = message.Result;
            JObject jsonResponse = JObject.Parse(jsonRaw);
            JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

            if (jsonEnumerableData.Count <= 0)
            {
                return (amount: null, qty: null);
                //throw new Exception($"No Data Received Error. Journal Entry Mismatch for {MaterialID} & {BussinessTransaction}");
            }
            else {
                decimal? amount = null;
                decimal? qty = null;
                foreach (JObject entry in jsonEnumerableData) {
                    if (!amount.HasValue) { 
                        amount = entry.Value<decimal?>("KCAMTCOMP") ?? default;
                    }

                    if (!qty.HasValue) { 
                        qty = entry.Value<decimal?>("KCVALUQTY") ?? default;

                    }
                
                }

                result = (amount: amount, qty: qty);
                return result;
            }
        }
        public string getRawMaterialReportData_SAPReport_Interval(int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYear) {
            
            string startingMonthName = new DateTime(2010, fiscalPeriodStart, 1).ToString("MMM");
            string endingMonthName = new DateTime(2010, fiscalPeriodEnd, 1).ToString("MMM");

            bool isValid = true;

            isValid = isValid && fiscalPeriodStart > 0;
            isValid = isValid && fiscalPeriodEnd <= 12;
            isValid = isValid && fiscalYear > 0;

            if ((fiscalPeriodEnd == fiscalPeriodStart) && isValid)
            {
                this.getRawMaterialReportData_SAPReport(fiscalPeriodEnd, fiscalYear);
                string result = "Success fetching data for " + startingMonthName + " " + fiscalYear;
                return result;
            }
            else if ((fiscalPeriodStart > fiscalPeriodEnd) && isValid)
            {
                return "Failed : Starting Month > Ending Month";
            }
            else if (isValid){
                int start = fiscalPeriodStart;

                while (start <= fiscalPeriodEnd) {
                    this.getRawMaterialReportData_SAPReport(start, fiscalYear);
                    start++;
                }
                string result = "Success fetching data from " 
                              + startingMonthName 
                              + " - " 
                              + endingMonthName 
                              + " " + fiscalYear;
                return result  ;
            
            }
            
            return "Failed :  Invalid input";
        }
        public string getRawMaterialReportData_SAPReport (int fiscalPeriod, int fiscalYear,int retry =3) {

            // Month fiscalPeriod 
            // Year  fiscalYear

            int updateCounter = 0;
            int addCounter = 0;

            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string RawMatReportURI = param.uriAPI["RawMatReportURI"];
            string fixRawMaterial = param.uriAPI["FixRM_FG_URI"];
            using (HttpClient client = new HttpClient()) {
                
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);


                // 
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;


                DateTime syncTime = DateTime.Now;
                while (more2Fetch) {
                    string formatedFiscalACCPeriod = fiscalPeriod < 10 ? "0" + fiscalPeriod.ToString()
                                                                        : fiscalPeriod.ToString();
                    formatedFiscalACCPeriod  += fiscalYear.ToString();
                    string currApiTarget = String.Format(RawMatReportURI, formatedFiscalACCPeriod, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;
                    
                    int tries = 1;
                    // Retry 3x

                    while ((tries <= retry) && (!result.IsSuccessStatusCode)) {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries ++;
                    }


                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;
                    

                    foreach (JObject entryData in jsonEnumerableData) { 
                        // Data 
                        int jsonFiscalPeriod = fiscalPeriod;
                        int jsonFiscalYear = fiscalYear;

                        string transactionTypeCode = entryData.Value<string?>("CACCBTT") ?? default;
                        string transactionTypeText = entryData.Value<string?>("TACCBTT") ?? default;


                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;
                        
                        string MaterialCode = entryData.Value<string?>("CMATERIAL") ?? default;
                        string MaterialText = entryData.Value<string?>("TMATERIAL") ?? default;

                        decimal Opening_QTY = entryData.Value<decimal?>("KCOPEN_QTY") ?? default;
                        decimal Opening_AMT = entryData.Value<decimal?>("KCOPEN_AMT") ?? default;

                        decimal InBalance_QTY = entryData.Value<decimal?>("KCIN_QTY") ?? default;
                        decimal InBalance_AMT = entryData.Value<decimal?>("KCIN_AMT") ?? default;
                        
                        decimal OutBalance_QTY = entryData.Value<decimal?>("KCOUT_QTY") ?? default;
                        decimal OutBalance_AMT = entryData.Value<decimal?>("KCOUT_AMT") ?? default;

                        decimal End_QTY = entryData.Value<decimal?>("KCEND_QTY") ?? default;
                        decimal End_AMT = entryData.Value<decimal?>("KCEND_AMT") ?? default;

                        string currencyCode  = entryData.Value<string?>("UCOPEN_AMT") ?? default;
                        string materialUOM = entryData.Value<string?>("UCOPEN_QTY") ?? default;

                        // //  301	Goods Receipt from Supplier					[ IN]
                        // if (transactionTypeCode.Equals("301"))
                        // {
                        //     (decimal? amount, decimal? qty) x = this.checkRawMaterialAndFinishedGoods(fiscalPeriod, fiscalYear, MaterialCode, transactionTypeCode, client, baseAPIFix: fixRawMaterial);

                        //     if (x.amount.HasValue)
                        //     {
                        //         InBalance_AMT = x.amount.GetValueOrDefault();
                        //     }

                        //     if (x.qty.HasValue)
                        //     {
                        //         InBalance_QTY = x.qty.GetValueOrDefault();
                        //     }
                        // }
                        // // 344	Goods Issue for Production					[OUT]
                        // // 345	Goods Issue for Consumption					[OUT]  --> GL Line Item Might be Emtpy
                        // //else if (transactionTypeCode.Equals("344") || transactionTypeCode.Equals("345"))
                        // else if (transactionTypeCode.Equals("344"))
                        // {
                        //     (decimal? amount, decimal? qty) x = this.checkRawMaterialAndFinishedGoods(fiscalPeriod, fiscalYear, MaterialCode, transactionTypeCode, client, baseAPIFix: fixRawMaterial);

                        //     if (x.amount.HasValue)
                        //     {
                        //         OutBalance_AMT = x.amount.GetValueOrDefault();
                        //     }

                        //     if (x.qty.HasValue)
                        //     {
                        //         OutBalance_QTY = x.qty.GetValueOrDefault();
                        //     }
                        // }


                        bool isInDB = this.taxcontext.RawMaterialReportDataContext.Any(rmt => rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode)
                                                                                        &&    !rmt.GLCode.Equals("Manual_Adjustment"));

                        bool isInMem = this.taxcontext.RawMaterialReportDataContext.Local.Any(rmt =>  rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode)
                                                                                        &&    !rmt.GLCode.Equals("Manual_Adjustment"));
                        
                    
                        if ((isInDB || isInMem)) {
                            bool isUpdate = false;
                            // Update
                            RawMaterialReportData existingEntry = null;
                            
                            if (isInDB) {
                                existingEntry = this.taxcontext.RawMaterialReportDataContext
                                                    .SingleOrDefault<RawMaterialReportData>(rmt => rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode)
                                                                                        &&    !rmt.GLCode.Equals("Manual_Adjustment"));
                                isUpdate = true;
                            } else if (false) { // Always False not valid path
                                existingEntry = this.taxcontext.RawMaterialReportDataContext.Local
                                                    .SingleOrDefault<RawMaterialReportData>(rmt => rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode)
                                                                                        &&    !rmt.GLCode.Equals("Manual_Adjustment"));
                                isUpdate = true;
                            }

                            if (isUpdate) {
                                
                                existingEntry.FiscalYear = fiscalYear;
                                existingEntry.FiscalPeriod = jsonFiscalPeriod;

                                existingEntry.GLText = GLText;
                                existingEntry.GLCode = GLCode;

                                existingEntry.transactionTypeCode = transactionTypeCode;
                                existingEntry.transactionTypeText = transactionTypeText;

                                existingEntry.materialCode = MaterialCode;
                                existingEntry.materialText = MaterialText;

                                existingEntry.OpeningBalance_Amount = Opening_AMT;
                                existingEntry.OpeningBalance_QTY = Opening_QTY;

                                existingEntry.InBalance_Amount = InBalance_AMT;
                                existingEntry.InBalance_QTY = InBalance_QTY;

                                existingEntry.OutBalance_Amount = OutBalance_AMT;
                                existingEntry.OutBalance_QTY = OutBalance_QTY;

                                existingEntry.EndingBalance_Amount = End_AMT;
                                existingEntry.EndingBalance_QTY = End_QTY;

                                existingEntry.currencyCode = currencyCode;
                                existingEntry.UOM = materialUOM;
                                
                                existingEntry.SyncTime = syncTime;
                                
                                this.taxcontext.Update<RawMaterialReportData>(existingEntry);
                                updateCounter++;
                                     
                            }

                        } 
                        else if (!(isInDB || isInMem)) 
                        {
                            // Add
                            RawMaterialReportData newReportEntry = new RawMaterialReportData();

                                newReportEntry.FiscalYear = fiscalYear;
                                newReportEntry.FiscalPeriod = jsonFiscalPeriod;

                                newReportEntry.GLText = GLText;
                                newReportEntry.GLCode = GLCode;

                                newReportEntry.transactionTypeCode = transactionTypeCode;
                                newReportEntry.transactionTypeText = transactionTypeText;

                                newReportEntry.materialCode = MaterialCode;
                                newReportEntry.materialText = MaterialText;

                                newReportEntry.OpeningBalance_Amount = Opening_AMT;
                                newReportEntry.OpeningBalance_QTY = Opening_QTY;

                                newReportEntry.InBalance_Amount = InBalance_AMT;
                                newReportEntry.InBalance_QTY = InBalance_QTY;

                                newReportEntry.OutBalance_Amount = OutBalance_AMT;
                                newReportEntry.OutBalance_QTY = OutBalance_QTY;

                                newReportEntry.EndingBalance_Amount = End_AMT;
                                newReportEntry.EndingBalance_QTY = End_QTY;

                                newReportEntry.currencyCode = currencyCode;
                                newReportEntry.UOM = materialUOM;
                                
                                newReportEntry.SyncTime = syncTime;

                            // safety measure
                            bool s1 = this.taxcontext.RawMaterialReportDataContext.Any(rmt =>  rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode)
                                                                                        &&    !rmt.GLCode.Equals("Manual_Adjustment"));

                            bool s2 = this.taxcontext.RawMaterialReportDataContext.Local.Any(rmt =>  rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode)
                                                                                        &&    !rmt.GLCode.Equals("Manual_Adjustment"));

                            if (!s1 && !s2 ) {
                                this.taxcontext.Add<RawMaterialReportData>(newReportEntry);
                                addCounter++;
                            }
                        }
                    }


                    skipAmount = skipAmount +  skipStep;
                }
            }

            this.taxcontext.SaveChanges();

            string reutValue = "";
            
            if ((addCounter + updateCounter) == 0) {
                reutValue = "Data Already in Database.";
            } else {
                string a = String.Concat(addCounter.ToString(), " new Data(s) added");
                string u = String.Concat(updateCounter.ToString(), " Data(s) updated");

                if  (addCounter > 0 && updateCounter > 0) {
                    reutValue = a +", "+ u + ".";
                } else {
                    if (addCounter > 0) {
                        reutValue = a + ".";
                    } else {
                        reutValue = u + ".";
                    }

                }

            }
            return reutValue;
        }

        public string getGoodsReportData_SAPReport_Interval(int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYear) {
            string startingMonthName = new DateTime(2010, fiscalPeriodStart, 1).ToString("MMM");
            string endingMonthName = new DateTime(2010, fiscalPeriodEnd, 1).ToString("MMM");

            bool isValid = true;

            isValid = isValid && fiscalPeriodStart > 0;
            isValid = isValid && fiscalPeriodEnd <= 12;
            isValid = isValid && fiscalYear > 0;

            if ((fiscalPeriodEnd == fiscalPeriodStart) && isValid)
            {
                this.getGoodsReportData_SAPReport(fiscalPeriodEnd, fiscalYear);
                string result = "Success fetching data for " + startingMonthName + " " + fiscalYear;
                return result;
            }
            else if ((fiscalPeriodStart > fiscalPeriodEnd) && isValid)
            {
                return "Failed : Starting Month > Ending Month";
            }
            else if (isValid){
                int start = fiscalPeriodStart;

                while (start <= fiscalPeriodEnd) {
                    this.getGoodsReportData_SAPReport(start, fiscalYear);
                    start++;
                }
                string result = "Success fetching data from " 
                              + startingMonthName 
                              + " - " 
                              + endingMonthName 
                              + " " + fiscalYear;
                return result  ;
            
            }
            
            return "Failed :  Invalid input";
        }
        public string getGoodsReportData_SAPReport (int fiscalPeriod, int fiscalYear,int retry =3) {

            // Month fiscalPeriod 
            // Year  fiscalYear

            int updateCounter = 0;
            int addCounter = 0;

            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string GoodsReportURI = param.uriAPI["FinishedGoodsReportURI"];
            using (HttpClient client = new HttpClient()) {
                
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);


                // 
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;


                DateTime syncTime = DateTime.Now;
                while (more2Fetch) {
                    string formatedFiscalACCPeriod = fiscalPeriod < 10 ? "0" + fiscalPeriod.ToString()
                                                                        : fiscalPeriod.ToString();
                    formatedFiscalACCPeriod  += fiscalYear.ToString();
                    string currApiTarget = String.Format(GoodsReportURI, formatedFiscalACCPeriod, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;
                    
                    int tries = 1;
                    // Retry 3x

                    while ((tries <= retry) && (!result.IsSuccessStatusCode)) {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries ++;
                    }


                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;
                    

                    foreach (JObject entryData in jsonEnumerableData) { 
                        // Data 
                        int jsonFiscalPeriod = fiscalPeriod;
                        int jsonFiscalYear = fiscalYear;

                        string transactionTypeCode = entryData.Value<string?>("CACCBTT") ?? default;
                        string transactionTypeText = entryData.Value<string?>("TACCBTT") ?? default;


                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;
                        
                        string MaterialCode = entryData.Value<string?>("CMATERIAL") ?? default;
                        string MaterialText = entryData.Value<string?>("TMATERIAL") ?? default;

                        decimal Opening_QTY = entryData.Value<decimal?>("KCOPEN_QTY") ?? default;
                        decimal Opening_AMT = entryData.Value<decimal?>("KCOPEN_AMT") ?? default;

                        decimal InBalance_QTY = entryData.Value<decimal?>("KCIN_QTY") ?? default;
                        decimal InBalance_AMT = entryData.Value<decimal?>("KCIN_AMT") ?? default;
                        
                        decimal OutBalance_QTY = entryData.Value<decimal?>("KCOUT_QTY") ?? default;
                        decimal OutBalance_AMT = entryData.Value<decimal?>("KCOUT_AMT") ?? default;

                        decimal End_QTY = entryData.Value<decimal?>("KCEND_QTY") ?? default;
                        decimal End_AMT = entryData.Value<decimal?>("KCEND_AMT") ?? default;

                        string currencyCode  = entryData.Value<string?>("UCOPEN_AMT") ?? default;
                        string materialUOM = entryData.Value<string?>("UCOPEN_QTY") ?? default;


                        bool isInDB = this.taxcontext.FinishedGoodsContext.Any(rmt => rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode));

                        bool isInMem = this.taxcontext.FinishedGoodsContext.Local.Any(rmt =>  rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode));
                        
                    
                        if ((isInDB || isInMem)) {
                            bool isUpdate = false;
                            // Update
                            GoodsReportData existingEntry = null;
                            
                            if (isInDB) {
                                existingEntry = this.taxcontext.FinishedGoodsContext
                                                    .SingleOrDefault<GoodsReportData>(rmt => rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode));
                                isUpdate = true;
                            } else if (false) { // Always False not valid path
                                existingEntry = this.taxcontext.FinishedGoodsContext.Local
                                                    .SingleOrDefault<GoodsReportData>(rmt => rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode));
                                isUpdate = true;
                            }

                            if (isUpdate) {
                                
                                existingEntry.FiscalYear = fiscalYear;
                                existingEntry.FiscalPeriod = jsonFiscalPeriod;

                                existingEntry.GLText = GLText;
                                existingEntry.GLCode = GLCode;

                                existingEntry.transactionTypeCode = transactionTypeCode;
                                existingEntry.transactionTypeText = transactionTypeText;

                                existingEntry.materialCode = MaterialCode;
                                existingEntry.materialText = MaterialText;

                                existingEntry.OpeningBalance_Amount = Opening_AMT;
                                existingEntry.OpeningBalance_QTY = Opening_QTY;

                                existingEntry.InBalance_Amount = InBalance_AMT;
                                existingEntry.InBalance_QTY = InBalance_QTY;

                                existingEntry.OutBalance_Amount = OutBalance_AMT;
                                existingEntry.OutBalance_QTY = OutBalance_QTY;

                                existingEntry.EndingBalance_Amount = End_AMT;
                                existingEntry.EndingBalance_QTY = End_QTY;

                                existingEntry.currencyCode = currencyCode;
                                existingEntry.UOM = materialUOM;
                                
                                existingEntry.SyncTime = syncTime;
                                
                                this.taxcontext.Update<GoodsReportData>(existingEntry);
                                updateCounter++;
                                     
                            }

                        } 
                        else if (!(isInDB || isInMem)) 
                        {
                            // Add
                            GoodsReportData newReportEntry = new GoodsReportData();

                                newReportEntry.FiscalYear = fiscalYear;
                                newReportEntry.FiscalPeriod = jsonFiscalPeriod;

                                newReportEntry.GLText = GLText;
                                newReportEntry.GLCode = GLCode;

                                newReportEntry.transactionTypeCode = transactionTypeCode;
                                newReportEntry.transactionTypeText = transactionTypeText;

                                newReportEntry.materialCode = MaterialCode;
                                newReportEntry.materialText = MaterialText;

                                newReportEntry.OpeningBalance_Amount = Opening_AMT;
                                newReportEntry.OpeningBalance_QTY = Opening_QTY;

                                newReportEntry.InBalance_Amount = InBalance_AMT;
                                newReportEntry.InBalance_QTY = InBalance_QTY;

                                newReportEntry.OutBalance_Amount = OutBalance_AMT;
                                newReportEntry.OutBalance_QTY = OutBalance_QTY;

                                newReportEntry.EndingBalance_Amount = End_AMT;
                                newReportEntry.EndingBalance_QTY = End_QTY;

                                newReportEntry.currencyCode = currencyCode;
                                newReportEntry.UOM = materialUOM;
                                
                                newReportEntry.SyncTime = syncTime;

                            // safety measure
                            bool s1 = this.taxcontext.FinishedGoodsContext.Any(rmt =>  rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode));

                            bool s2 = this.taxcontext.FinishedGoodsContext.Local.Any(rmt =>  rmt.FiscalPeriod == jsonFiscalPeriod
                                                                                        &&    rmt.FiscalYear == fiscalYear
                                                                                        &&    rmt.materialCode.Equals(MaterialCode)
                                                                                        &&    rmt.transactionTypeCode.Equals(transactionTypeCode));

                            if (!s1 && !s2 ) {
                                this.taxcontext.Add<GoodsReportData>(newReportEntry);
                                addCounter++;
                            }
                        }
                    }


                    skipAmount = skipAmount +  skipStep;
                }
            }

            this.taxcontext.SaveChanges();

            string reutValue = "";
            
            if ((addCounter + updateCounter) == 0) {
                reutValue = "Data Already in Database.";
            } else {
                string a = String.Concat(addCounter.ToString(), " new Data(s) added");
                string u = String.Concat(updateCounter.ToString(), " Data(s) updated");

                if  (addCounter > 0 && updateCounter > 0) {
                    reutValue = a +", "+ u + ".";
                } else {
                    if (addCounter > 0) {
                        reutValue = a + ".";
                    } else {
                        reutValue = u + ".";
                    }

                }

            }
            return reutValue;
        }


        public string getBalanceSheetData_SAPReport_Interval(int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYear) {

            string startingMonthName = new DateTime(2010, fiscalPeriodStart, 1).ToString("MMM");
            string endingMonthName = new DateTime(2010, fiscalPeriodEnd, 1).ToString("MMM");

            bool isValid = true;

            isValid = isValid && fiscalPeriodStart > 0;
            isValid = isValid && fiscalPeriodEnd <= 12;
            isValid = isValid && fiscalYear > 0;

            if ((fiscalPeriodEnd == fiscalPeriodStart) && isValid)
            {
                this.getBalanceSheetData_SAPReport(fiscalPeriodEnd, fiscalYear);
                string result = "Success fetching data for " + startingMonthName + " " + fiscalYear;
                return result;
            }
            else if ((fiscalPeriodStart > fiscalPeriodEnd) && isValid)
            {
                return "Failed : Starting Month > Ending Month";
            }
            else if (isValid){
                int start = fiscalPeriodStart;

                while (start <= fiscalPeriodEnd) {
                    this.getBalanceSheetData_SAPReport(start, fiscalYear);
                    start++;
                }
                string result = "Success fetching data from " 
                              + startingMonthName 
                              + " - " 
                              + endingMonthName 
                              + " " + fiscalYear;
                return result  ;
            
            }
            
            return "Failed :  Invalid input";
        }
        public string getBalanceSheetData_SAPReport(int fiscalPeriod, int fiscalYear, int retry = 3) {
            // Month fiscalPeriod 
            // Year  fiscalYear

            int updateCounter = 0;
            int addCounter = 0;

            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string BS_URI = param.uriAPI["BalanceSheetReportURI"];
            
            using (HttpClient client = new HttpClient()) {

                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // 
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;


                DateTime syncTime = DateTime.Now;

                while (more2Fetch) {
                    string currApiTarget = String.Format(BS_URI, fiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();



                    HttpResponseMessage result = responseTask.Result;
                    
                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode)) {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries ++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;

                    foreach(JObject entryData in jsonEnumerableData) {
                        int jsonFiscalPeriod = entryData.Value<int?>("CFISCPER") ?? default;

                        string closingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal currencyAmount = entryData.Value<decimal?>("KCAMOUNT_CURRCOMP") ?? default;
                        string currencyCode = entryData.Value<string?>("RCAMOUNT_CURRCOMP") ?? default;
                        
                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;

                        bool isSkip = GLCode.Equals("0BSRESULT");
                        bool isValidGL = true;
                        isValidGL &= (GLCode.StartsWith("1")        || 
                                      GLCode.StartsWith("2")        || 
                                      GLCode.StartsWith("4")        || 
                                      GLCode.StartsWith("9"));
                    
                        bool isInDB = this.taxcontext.BalanceSheetContext.Any(pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                                                &&    pnl.FiscalYear == fiscalYear
                                                                                &&    pnl.GLCode.Equals(GLCode)
                                                                                &&    pnl.closingStep.Equals(closingStep));

                        if (isInDB && isValidGL) {
                            // Update
                            bool isUpdate = false;
                            BalanceSheetReportData existingEntry = null;
                            if (isInDB) {
                                existingEntry = this.taxcontext.BalanceSheetContext.SingleOrDefault(pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                                                &&    pnl.FiscalYear == fiscalYear
                                                                                &&    pnl.GLCode.Equals(GLCode)
                                                                                &&    pnl.closingStep.Equals(closingStep));
                                isUpdate = true;
                            }

                            if (isUpdate) {
                                
                                existingEntry.FiscalYear = fiscalYear;
                                existingEntry.FiscalPeriod = jsonFiscalPeriod;

                                existingEntry.closingStep = closingStep;

                                existingEntry.currencyAmount = currencyAmount;
                                existingEntry.currencyCode = currencyCode;

                                existingEntry.GLText = GLText;
                                existingEntry.GLCode = GLCode;
                                
                                existingEntry.SyncTime = syncTime;
                                if (!isSkip) {
                                    this.taxcontext.Update<BalanceSheetReportData>(existingEntry);
                                    updateCounter++;
                                }       
                            }

                        } else if (!isInDB && isValidGL) {
                            // Add
                            BalanceSheetReportData newReportEntry = new BalanceSheetReportData();
                            newReportEntry.FiscalYear = fiscalYear;
                            newReportEntry.FiscalPeriod = jsonFiscalPeriod;

                            newReportEntry.closingStep = closingStep;

                            newReportEntry.currencyAmount = currencyAmount;
                            newReportEntry.currencyCode = currencyCode;

                            newReportEntry.GLText = GLText;
                            newReportEntry.GLCode = GLCode;
                            
                            newReportEntry.SyncTime = syncTime;

                            // safety measure
                            bool s1 = this.taxcontext.BalanceSheetContext.Any(pnl => pnl.FiscalPeriod == newReportEntry.FiscalPeriod
                                                                                    &&    pnl.FiscalYear == newReportEntry.FiscalYear 
                                                                                    &&    pnl.GLCode.Equals(newReportEntry.GLCode)
                                                                                    &&    pnl.closingStep.Equals(closingStep));

                            bool s2 = this.taxcontext.BalanceSheetContext.Local.Any(pnl => pnl.FiscalPeriod == newReportEntry.FiscalPeriod
                                                                                        &&    pnl.FiscalYear == newReportEntry.FiscalYear 
                                                                                        &&    pnl.GLCode.Equals(newReportEntry.GLCode)
                                                                                        &&    pnl.closingStep.Equals(closingStep));

                            if (!s1 && !s2 && !isSkip) {
                                this.taxcontext.Add<BalanceSheetReportData>(newReportEntry);
                                addCounter++;
                            }

                        }
                    
                    
                    }

                    // Skip amount
                    skipAmount = skipAmount + skipStep;

                }

            }
            this.taxcontext.SaveChanges();

            //Container
            string reutValue = "";
            
            if ((addCounter + updateCounter) == 0) {
                reutValue = "Data Already in Database.";
            } else {
                string a = String.Concat(addCounter.ToString(), " new Data(s) added");
                string u = String.Concat(updateCounter.ToString(), " Data(s) updated");

                if  (addCounter > 0 && updateCounter > 0) {
                    reutValue = a +", "+ u + ".";
                } else {
                    if (addCounter > 0) {
                        reutValue = a + ".";
                    } else {
                        reutValue = u + ".";
                    }

                }

            }


            return reutValue;
        }

        public string checkBalanceSheetData_SAPReport(int fiscalPeriod, int fiscalYear, int retry = 3)
        {
            int updateCounter = 0;
            int addCounter = 0;

            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string BS_URI = param.uriAPI["BalanceSheetReportURI"];

            //check if period lock or period hasn't been generate
            PeriodLock? islock = this.taxcontext.PeriodLockContext.FirstOrDefault(a => a.FiscalPeriod == fiscalPeriod && a.FiscalYear == fiscalYear) ?? null;
            if(islock.isLock == "y" || islock.isLock == null)
            {
                return "success";
            }

            using (HttpClient client = new HttpClient())
            {

                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // 
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;


                DateTime syncTime = DateTime.Now;

                while (more2Fetch)
                {
                    string currApiTarget = String.Format(BS_URI, fiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();



                    HttpResponseMessage result = responseTask.Result;

                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode))
                    {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;

                    foreach (JObject entryData in jsonEnumerableData)
                    {
                        int jsonFiscalPeriod = entryData.Value<int?>("CFISCPER") ?? default;

                        string closingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal currencyAmount = entryData.Value<decimal?>("KCAMOUNT_CURRCOMP") ?? default;
                        string currencyCode = entryData.Value<string?>("RCAMOUNT_CURRCOMP") ?? default;

                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;

                        bool isSkip = GLCode.Equals("0BSRESULT");
                        bool isValidGL = true;
                        isValidGL &= (GLCode.StartsWith("1") ||
                                      GLCode.StartsWith("2") ||
                                      GLCode.StartsWith("4") ||
                                      GLCode.StartsWith("9"));

                        bool isInDB = this.taxcontext.BalanceSheetContext.Any(pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                                                && pnl.FiscalYear == fiscalYear
                                                                                && pnl.GLCode.Equals(GLCode)
                                                                                && pnl.closingStep.Equals(closingStep));
                        bool ValueTrueDB = this.taxcontext.BalanceSheetContext.Any(pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                                                && pnl.FiscalYear == fiscalYear
                                                                                && pnl.GLCode.Equals(GLCode)
                                                                                && pnl.closingStep.Equals(closingStep)
                                                                                && pnl.currencyAmount == currencyAmount);

                        if (!isInDB && isValidGL)
                        {
                            // condition : data not in DB
                            return "Data for | GL Text : " + GLText + " Closing Step : " + closingStep + " | Don't exist in DB";
                        }
                        else if(!ValueTrueDB && isValidGL)
                        {
                            //condition : amount different / need to be updated
                            return "Data for | GL Text : " + GLText + " Closing Step : " + closingStep + " | Need to be updated";
                        }

                        // Skip amount
                        skipAmount = skipAmount + skipStep;

                    }

                }

                
            }
            return "success";
        }

        public string checkBalanceSheetData_SAPReport_Interval(int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYear)
        {

            string startingMonthName = new DateTime(2010, fiscalPeriodStart, 1).ToString("MMM");
            string endingMonthName = new DateTime(2010, fiscalPeriodEnd, 1).ToString("MMM");

            bool isValid = true;

            isValid = isValid && fiscalPeriodStart > 0;
            isValid = isValid && fiscalPeriodEnd <= 12;
            isValid = isValid && fiscalYear > 0;

            if ((fiscalPeriodEnd == fiscalPeriodStart) && isValid)
            {
                string result = this.checkBalanceSheetData_SAPReport(fiscalPeriodEnd, fiscalYear);
                return result;
            }
            else if ((fiscalPeriodStart > fiscalPeriodEnd) && isValid)
            {
                return "Failed : Starting Month > Ending Month";
            }
            else if (isValid)
            {
                int start = fiscalPeriodStart;
                string result = "success";

                while (start <= fiscalPeriodEnd && result == "success")
                {
                    result = this.checkBalanceSheetData_SAPReport(start, fiscalYear);
                    start++;
                }

                return result;

            }

            return "Failed :  Invalid input";
        }

        public async Task getUOMfromSAP()
        {

            // Get param
            Parameters param = new Parameters();

            // Create HttpClient
            HttpClient client = new HttpClient();
            byte[] byteArray = Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]);
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));


            // Dispose param object
            param = null;

            // UnitCodeCollection
            string uriTarget = "https://my432668.businessbydesign.cloud.sap/sap/byd" +
                               "/odata/cust/v1/khcustomerinvoice" +
                               "/ItemMainPriceMeasureUnitCodeCollection?$format=json";

            // await the result
            HttpResponseMessage responseMessage = await client.GetAsync(uriTarget);


            // if Success
            if (!responseMessage.IsSuccessStatusCode) {
                throw new Exception("Failed Fethcing SAP : Unit of Measurement Data. \nCheck Internet Cnnection.");
            }

            // Change httpResponseMessage to string
            string jsonRaw = await responseMessage.Content.ReadAsStringAsync();
            JArray? jsonEnumerableData = ((JArray)JObject.Parse(jsonRaw)["d"]["results"]) ?? new JArray();

            DateTime currTime = DateTime.Now;
            foreach (JObject UOMEntry in jsonEnumerableData) {
                uomMapping nMap = this.taxcontext.uomMapping.FirstOrDefault(c => UOMEntry.Value<JToken>("Code").ToString().Equals(c.SAP_UOM)) ?? null;
                if (nMap == null) {
                    nMap = new uomMapping();
                    nMap.SAP_UOM = (UOMEntry.Value<JToken>("Code") ?? "ERROR - SAP_UOM" + DateTime.Now).ToString();
                    nMap.SAP_Description = (UOMEntry.Value<JToken>("Description") ?? "ERROR - DESC -" + DateTime.Now).ToString();
                    nMap.USER_UOM = (UOMEntry.Value<JToken>("Code") ?? "ERROR - SAP_UOM" + DateTime.Now).ToString();
                    nMap.edited_by = "Admin@Bravura";
                    nMap.Last_Modified = currTime;
                    this.taxcontext.uomMapping.Add(nMap);
                } else {
                    nMap.SAP_UOM = (UOMEntry.Value<JToken>("Code") ?? "ERROR - SAP_UOM" + DateTime.Now).ToString();
                    nMap.SAP_Description = (UOMEntry.Value<JToken>("Description") ?? "ERROR - DESC -" + DateTime.Now).ToString();
                    nMap.USER_UOM = (UOMEntry.Value<JToken>("Code") ?? "ERROR - SAP_UOM" + DateTime.Now).ToString();
                    nMap.Last_Modified = currTime;
                    nMap.edited_by = "Admin@Bravura";

                    this.taxcontext.uomMapping.Update(nMap);
                }
            }

            this.taxcontext.SaveChanges();
            client.Dispose();
        }


        public async Task getInspectionData(DateOnly tanggalDariString, DateOnly tanggalSampaiString,int retry = 3) {

            //tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss")
            string DateFrom = tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ssZ");
            string DateTo = tanggalSampaiString.AddDays(1).ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ssZ");


            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                Encoding.ASCII.GetBytes(
                                param.securityWorkcenter["Username"] + ":" +
                                param.securityWorkcenter["Password"]));



            using (HttpClient client = new HttpClient()) {

                // Authorization
                client.DefaultRequestHeaders
                      .Authorization = new System.Net.Http.Headers
                                        .AuthenticationHeaderValue
                                        ("Basic", auth);

                //Note 
                // Change le to lt
                // less than or equal -> less than
                string uriAPI = String.Concat(param.uriAPI["Inspection"],
                "&$expand=Finding/FindingCategory,BusinessTransactionDocumentReference&$filter=CreationDateTime ge datetimeoffset'{0}' "
                + "and CreationDateTime le datetimeoffset'{1}'"
                + "&$top=100&$skip={2}");


                int skipEntry = 0;


                int entryAmount = 1968;

                while (entryAmount >= 100) {
                    string currApiTarget = String.Format(uriAPI, DateFrom, DateTo, skipEntry);


                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;
                    
                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode)) {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries ++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    entryAmount = jsonEnumerableData.Count;

                    //data.Value<JToken>("ReleaseStatusCode")?.ToString();
                    foreach (JObject entryData in jsonEnumerableData) {
                        string? inspectionID = entryData.Value<string?>("ID");
                        DateTime? lastChange = entryData.Value<DateTime?>("LastChangeDateTime");

                        // Check is in taxcontext
                        // on MEM check it too
                        Inspection inspectionData = this.taxcontext.InspectionContext.SingleOrDefault(i => i.InspectionID.Equals(inspectionID));
                        bool isAdd = !this.taxcontext.InspectionContext.Any<Inspection>(ii => ii.InspectionID.Equals(inspectionID));
                        bool isUpdate = false;
                        if (isAdd) {
                            inspectionData = new Inspection();
                        } else {
                            isUpdate = inspectionData.LastChangeDateTime != lastChange;
                        }

                        if (isAdd || isUpdate) {
                            inspectionData.InspectionID = inspectionID ?? "ERROR NO INSPECTION ID";
                            inspectionData.LastChangeDateTime = lastChange;

                            // RAW Json Parsing
                            inspectionData.IdentifiedStockID = entryData.Value<string>("ID1") ?? "NO STOCK ID";
                            string materialID = entryData.Value<string>("ProductID");
                            inspectionData.MaterialGroup = this.taxcontext.ProductGroupContext.Where(a => a.MaterialID == materialID).Select(a => a.MaterialGroup).FirstOrDefault() ?? "?? No Material Group ??";
                            inspectionData.MaterialID = entryData.Value<string>("ProductID");

                            inspectionData.InspectionQuantity = entryData.Value<decimal?>("InspectionQuantity");
                            inspectionData.SampleQuantity = entryData.Value<decimal?>("SampleDrawingQuantity");

                            inspectionData.UnitCode = entryData.Value<string>("unitCode");
                            inspectionData.Description = entryData.Value<string>("Description");

                            inspectionData.LifeCycleStatusCode = entryData.Value<string?>("LifeCycleStatusCode");
                            inspectionData.SkippingStatusCode = entryData.Value<string?>("SkippingStatusCode");

                            inspectionData.ProposedAcceptanceStatusCode = entryData.Value<string>("ProposedAcceptanceStatusCode");

                            inspectionData.CreationDateTime = entryData.Value<DateTime?>("CreationDateTime");

                            //inspectionData.ProductionDateTime = entryData.Value<DateTime?>("EndDate");
                            DateTime? prodDate = DateTime.MinValue;

                            JArray BTDRArray = entryData.Value<JArray>("BusinessTransactionDocumentReference");
                            foreach (JToken reff in BTDRArray) {
                                prodDate = reff.Value<DateTime?>("EndDateTime");
                            }

                            inspectionData.ProductionDateTime = prodDate;


                        }

                        if (isAdd) {
                            this.taxcontext.Add<Inspection>(inspectionData);
                        } else if (isUpdate) {
                            this.taxcontext.Update<Inspection>(inspectionData);
                        }

                        // Now Inspection Finding
                        // .Value<JArray>("PRPDisplayName");
                        JArray InspectionFindingArray = entryData.Value<JArray>("Finding");

                        foreach (JToken finding in InspectionFindingArray) {

                            string findingID = finding.Value<string>("ID");
                            InspectionFinding findingInDB = this.taxcontext.InspectionFindingContext.SingleOrDefault<InspectionFinding>(p => p.FindingID.Equals(findingID));
                            if (isAdd) { findingInDB = new InspectionFinding(); }

                            if (isAdd || isUpdate) {

                                findingInDB.FindingID = findingID;

                                findingInDB.InspectionID = inspectionData.InspectionID;
                                findingInDB.IdentifiedStockID = inspectionData.IdentifiedStockID;

                                findingInDB.FindingValue = finding.Value<string?>("Description");

                                // Try 
                                findingInDB.FindingCode = finding.Value<JArray>("FindingCategory")[0].Value<string>("ID");
                                findingInDB.FindingName = finding.Value<JArray>("FindingCategory")[0].Value<string>("Name");

                            }

                            if (isAdd) {
                                this.taxcontext.Add<InspectionFinding>(findingInDB);
                            } else if (isUpdate) {
                                this.taxcontext.Update<InspectionFinding>(findingInDB);
                            }


                        }


                    }


                    skipEntry = skipEntry + 100;
                }



                this.taxcontext.SaveChanges();

            }



        }



        // Test Update Using already existed data only test Data Processing processInvoice

        //public async Task getPNLData_OBSELETE(DateOnly tanggalDariString, DateOnly tanggalSampaiString) {



        //    //tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss")
        //    string DateFrom = tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");
        //    string DateTo = tanggalSampaiString.AddDays(1).ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");


        //    Parameters param = new Parameters();
        //    string auth = Convert.ToBase64String(
        //                        Encoding.ASCII.GetBytes(
        //                        param.securityWorkcenter["Username"] + ":" +
        //                        param.securityWorkcenter["Password"]));



        //    using (HttpClient client = new HttpClient()) {

        //        // Authorization
        //        client.DefaultRequestHeaders
        //              .Authorization = new System.Net.Http.Headers
        //                                .AuthenticationHeaderValue
        //                                ("Basic", auth);
        //        //Note 
        //        // Change le to lt
        //        // less than or equal -> less than
        //        string uriAPI = String.Concat(param.uriAPI["ProfitnLoss"],
        //          "&$expand=Item&$filter=PostingDate ge datetime'{0}' "
        //        + "and PostingDate le datetime'{1}'"
        //        + "&$top=100&$skip={2}");

        //        int skipEntry = 0;


        //        int entryAmount = 0;

        //        bool latch = true;
        //        while (entryAmount == 100 || latch) {
        //            latch = false;
        //            string currApiTarget = String.Format(uriAPI, DateFrom, DateTo, skipEntry);


        //            Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
        //            responseTask.Wait();

        //            HttpResponseMessage result = responseTask.Result;

        //            if (!result.IsSuccessStatusCode)
        //            {
        //                throw new Exception("Failed to fetch data from OData service.");
        //            }

        //            Task<string> message = result.Content.ReadAsStringAsync();
        //            message.Wait();

        //            string jsonRaw = message.Result;
        //            JObject jsonResponse = JObject.Parse(jsonRaw);
        //            JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


        //            // How much data we fetch
        //            entryAmount = jsonEnumerableData.Count;

        //            //data.Value<JToken>("ReleaseStatusCode")?.ToString();
        //            foreach (JObject entryData in jsonEnumerableData) {
        //                string? ObjectID = entryData.Value<string?>("ObjectID");
        //                DateTime? lastChange = entryData.Value<DateTime?>("LastChangeDateTime");

        //                // Check is in taxcontext
        //                // on MEM check it too
        //                PNLJournalInfo PNLJournalInfoData = this.taxcontext.PNLJournalInfoContext.Local.SingleOrDefault<PNLJournalInfo>(i => i.ObjectID == ObjectID) ?? null;


        //                bool isAdd = PNLJournalInfoData == null;
        //                bool isUpdate = false;
        //                if (isAdd) {
        //                    PNLJournalInfoData = new PNLJournalInfo();
        //                } else {
        //                    isUpdate = PNLJournalInfoData.LastChangeDateTime != lastChange;
        //                }

        //                if (isAdd || isUpdate) {
        //                    PNLJournalInfoData.ObjectID = ObjectID ?? "ERROR NO OBJECT ID";
        //                    PNLJournalInfoData.LastChangeDateTime = lastChange;

        //                    // RAW Json Parsing
        //                    PNLJournalInfoData.PNLJournalID = entryData.Value<string>("ID") ?? "";
        //                    PNLJournalInfoData.CurrencyConversionDate = entryData.Value<DateTime?>("CurrencyConversionDate") ?? DateTime.MinValue;

        //                    PNLJournalInfoData.CancellationDocumentIndicator = entryData.Value<bool?>("CancellationDocumentIndicator");

        //                    PNLJournalInfoData.OriginalEntryDocumentDate = entryData.Value<DateTime?>("OriginalEntryDocumentDate") ?? DateTime.MinValue;
        //                    PNLJournalInfoData.PostingDate = entryData.Value<DateTime?>("PostingDate") ?? DateTime.MinValue;

        //                    PNLJournalInfoData.SetOfBooksID = entryData.Value<string?>("SetOfBooksID") ?? "ERROR ID";
        //                    PNLJournalInfoData.TypeCode = entryData.Value<string?>("TypeCode");
        //                    PNLJournalInfoData.TypeCodeText = entryData.Value<string?>("TypeCodeText");

        //                    PNLJournalInfoData.AccountingClosingStepCode = entryData.Value<string?>("AccountingClosingStepCode");
        //                    PNLJournalInfoData.AccountingClosingStepCodeText = entryData.Value<string?>("AccountingClosingStepCodeText");

        //                    PNLJournalInfoData.AccountingPeriodID = entryData.Value<string?>("AccountingPeriodID");
        //                    PNLJournalInfoData.FormattedID = entryData.Value<string?>("FormattedID");

        //                    PNLJournalInfoData.ObjectNodeTypeCode = entryData.Value<string?>("ObjectNodeTypeCode");
        //                    PNLJournalInfoData.ObjectNodeTypeCodeText = entryData.Value<string?>("ObjectNodeTypeCodeText");

        //                    PNLJournalInfoData.ObjectTypeCode = entryData.Value<string?>("ObjectTypeCode");
        //                    PNLJournalInfoData.ObjectTypeCodeText = entryData.Value<string?>("ObjectTypeCodeText");

        //                    PNLJournalInfoData.ExchangeRate = entryData.Value<decimal?>("ExchangeRate");



        //                    PNLJournalInfoData.CreationDateTime = entryData.Value<DateTime?>("CreationDateTime");

        //                }

        //                if (isAdd) {
        //                    this.taxcontext.Add<PNLJournalInfo>(PNLJournalInfoData);
        //                } else if (false) {
        //                    this.taxcontext.Update<PNLJournalInfo>(PNLJournalInfoData);
        //                }

        //                // Now PNLJournalItem -> 
        //                // .Value<JArray>("PRPDisplayName");
        //                JArray PNLItemArray = entryData.Value<JArray>("Item");

        //                foreach (JToken PNLItemJsonObject in PNLItemArray) {

        //                    string PNLItemObjectID = PNLItemJsonObject.Value<string>("ObjectID");
        //                    PNLJournalItem PNLItem = this.taxcontext.PNLJournalItemContext.Local
        //                                                            .SingleOrDefault<PNLJournalItem>(p => p.ObjectID == PNLItemObjectID);
        //                    bool isAddItem = isAdd && (PNLItem == null);
        //                    bool isUpdateItem = false;

        //                    if (isAddItem) {
        //                        PNLItem = new PNLJournalItem();

        //                    } else {
        //                        isUpdateItem = isUpdate && (PNLItem != null);
        //                    }

        //                    if (isAddItem || isUpdateItem) {

        //                        PNLItem.ObjectID = PNLItemObjectID;
        //                        PNLItem.ParentObjectID = PNLJournalInfoData.ObjectID;

        //                        PNLItem.CancelledIndicator = PNLItemJsonObject.Value<bool?>("CancelledIndicator");
        //                        PNLItem.ChartOfAccountsCode = PNLItemJsonObject.Value<string?>("ChartOfAccountsCode");
        //                        PNLItem.ChartOfAccountsCodeText = PNLItemJsonObject.Value<string?>("ChartOfAccountsCodeText");

        //                        PNLItem.ChartOfAccountsItemCode = PNLItemJsonObject.Value<string?>("ChartOfAccountsItemCode");
        //                        PNLItem.ChartOfAccountsItemCodeText = PNLItemJsonObject.Value<string?>("ChartOfAccountsItemCodeText");

        //                        PNLItem.DebitCreditCode = PNLItemJsonObject.Value<string?>("DebitCreditCode");
        //                        PNLItem.DebitCreditCodeText = PNLItemJsonObject.Value<string?>("DebitCreditCodeText");

        //                        PNLItem.ExpenseClassificationFunctionalAreaCode = PNLItemJsonObject.Value<string?>("ExpenseClassificationFunctionalAreaCode");
        //                        PNLItem.ExpenseClassificationFunctionalAreaCodeText = PNLItemJsonObject.Value<string?>("ExpenseClassificationFunctionalAreaCodeText");

        //                        PNLItem.GeneralLedgerMovementTypeCode = PNLItemJsonObject.Value<string?>("GeneralLedgerMovementTypeCode");
        //                        PNLItem.GeneralLedgerMovementTypeCodeText = PNLItemJsonObject.Value<string?>("GeneralLedgerMovementTypeCodeText");

        //                        PNLItem.LineItemCurrencyAmount = PNLItemJsonObject.Value<decimal?>("LineItemCurrencyAmount");
        //                        PNLItem.LineItemCurrencyCode = PNLItemJsonObject.Value<string?>("LineItemCurrencyCode");
        //                        PNLItem.LineItemCurrencyCodeText = PNLItemJsonObject.Value<string?>("LineItemCurrencyCodeText");

        //                        PNLItem.LocalCurrencyAmount = PNLItemJsonObject.Value<decimal?>("LocalCurrencyAmount");
        //                        PNLItem.LocalCurrencyCode = PNLItemJsonObject.Value<string?>("LocalCurrencyCode");
        //                        PNLItem.LocalCurrencyCodeText = PNLItemJsonObject.Value<string?>("LocalCurrencyCodeText");

        //                        PNLItem.OriginalEntryDocumentItemTypeCode = PNLItemJsonObject.Value<string?>("OriginalEntryDocumentItemTypeCode");
        //                        PNLItem.OriginalEntryDocumentItemTypeCodeText = PNLItemJsonObject.Value<string?>("OriginalEntryDocumentItemTypeCodeText");

        //                        // FORMATED ID
        //                        PNLItem.FormattedID = PNLItemJsonObject.Value<string?>("FormattedID");


        //                        PNLItem.ObjectTypeCode = PNLItemJsonObject.Value<string?>("ObjectTypeCode");
        //                        PNLItem.ObjectTypeCodeText = PNLItemJsonObject.Value<string?>("ObjectTypeCodeText");

        //                        PNLItem.SubledgerAccountLineItemTypeCode = PNLItemJsonObject.Value<string?>("SubledgerAccountLineItemTypeCode");
        //                        PNLItem.SubledgerAccountLineItemTypeCodeText = PNLItemJsonObject.Value<string?>("SubledgerAccountLineItemTypeCodeText");

        //                        // Valuation
        //                        PNLItem.ValuationQuantity = PNLItemJsonObject.Value<decimal?>("ValuationQuantity");
        //                        PNLItem.ValuationQuantityTypeCode = PNLItemJsonObject.Value<string?>("ValuationQuantityTypeCode");
        //                        PNLItem.ValuationQuantityTypeCodeText = PNLItemJsonObject.Value<string?>("ValuationQuantityTypeCodeText");

        //                        PNLItem.unitCode = PNLItemJsonObject.Value<string?>("unitCode");
        //                        PNLItem.unitCodeText = PNLItemJsonObject.Value<string?>("unitCodeText");

        //                        PNLItem.ProductTypeCode = PNLItemJsonObject.Value<string?>("ProductTypeCode");
        //                        PNLItem.ProductTypeCodeText = PNLItemJsonObject.Value<string?>("ProductTypeCodeText");


        //                    }

        //                    if (false) {
        //                        this.taxcontext.Add<PNLJournalItem>(PNLItem);
        //                    } else if (false) {
        //                        this.taxcontext.Update<PNLJournalItem>(PNLItem);
        //                    }
        //                }
        //                this.taxcontext.SaveChanges();
        //            }


        //            skipEntry = skipEntry + 100;

        //        }

        //        // this.taxcontext.SaveChanges();
        //    }
        //}

        //public async Task getPNLData(DateOnly tanggalDariString, DateOnly tanggalSampaiString, string coa)
        //{

        //    //tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss") 
        //    string DateFrom = tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");
        //    string DateTo = tanggalSampaiString.AddDays(1).ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");


        //    Parameters param = new Parameters();
        //    string auth = Convert.ToBase64String(
        //                          Encoding.ASCII.GetBytes(
        //                          param.securityWorkcenter["Username"] + ":" +
        //                          param.securityWorkcenter["Password"]));


        //    //Filter COA
        //    // -> COA must start with 0-9
        //    string coaStart = "";

        //    if (coa.Length > 0) {
        //        coaStart = Char.ToString(coa[0]);
        //        bool isNumerical = int.TryParse(coaStart, out _);
        //        if (!isNumerical) {
        //            coa = " ";
        //        }
        //    }




        //    using (HttpClient client = new HttpClient())
        //    {

        //        // Authorization 
        //        client.DefaultRequestHeaders
        //               .Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
        //        //Note  
        //        // Change le to lt 
        //        // less than or equal -> less than 
        //        //string uriAPI = String.Concat(param.uriAPI["ProfitnLoss"],  
        //        //  "&$expand=Item&$filter=PostingDate ge datetime'{0}' " 
        //        //+ "& PostingDate lt datetime'{1}'" 
        //        //+ "&$top=100&$skip={2}"); 
        //        string uriAPI = "";



        //        if (coa != null || coa != " " || coa != "")
        //        {
        //            uriAPI = String.Concat(param.uriAPI["ProfitnLossItem"],
        //            "&$filter=PostingDate ge datetime'{0}' and PostingDate le datetime'{1}' and startswith(ChartOfAccountsItemCode, '{3}')"
        //            + "&$top=100&$skip={2}");

        //            //Testing
        //            // uriAPI = String.Concat(param.uriAPI["ProfitnLossItem"], 
        //            // "&$filter=(PostingDate ge datetime'{0}' and PostingDate le datetime'{1}') and (startswith(ChartOfAccountsItemCode, '3111') eq 'true')" 
        //            // + "&$top=100&$skip={2}"); 
        //        } else {
        //            uriAPI = String.Concat(param.uriAPI["ProfitnLossItem"],
        //            "&$filter=PostingDate ge datetime'{0}' and PostingDate lt datetime'{1}'"
        //            + "&$top=100&$skip={2}");
        //        }


        //        int skipEntry = 0;
        //        bool nextData = true;


        //        //int entryAmount = 1968; 

        //        while (nextData == true)
        //        {
        //            string currApiTarget = " ";
        //            if (coa != null || coa != " ")
        //            {
        //                currApiTarget = String.Format(uriAPI, DateFrom, DateTo, skipEntry, coaStart);
        //                // currApiTarget = String.Format(uriAPI, DateFrom, DateTo, skipEntry); 
        //            }
        //            else
        //            {
        //                currApiTarget = String.Format(uriAPI, DateFrom, DateTo, skipEntry);
        //            }


        //            Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
        //            responseTask.Wait();

        //            HttpResponseMessage result = responseTask.Result;

        //            if (!result.IsSuccessStatusCode)
        //            {
        //                throw new Exception("Failed to fetch data from OData service.");
        //            }

        //            Task<string> message = result.Content.ReadAsStringAsync();
        //            message.Wait();

        //            string jsonRaw = message.Result;
        //            JObject jsonResponse = JObject.Parse(jsonRaw);
        //            JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

        //            if (jsonEnumerableData.Count() == 0)
        //            {
        //                nextData = false;
        //                continue;
        //            }

        //            // How much data we fetch 
        //            //entryAmount = jsonEnumerableData.Count; 

        //            //data.Value<JToken>("ReleaseStatusCode")?.ToString(); 
        //            foreach (JObject entryData in jsonEnumerableData)
        //            {
        //                string ObjectID = entryData.Value<string>("ObjectID") ?? " ";
        //                PNLJournalItem existingjournal = this.taxcontext.PNLJournalItemContext.FirstOrDefault(a => a.ObjectID == ObjectID);

        //                if (existingjournal == null)
        //                {
        //                    existingjournal = new PNLJournalItem();
        //                    existingjournal.ObjectID = ObjectID;
        //                    existingjournal.ChartOfAccountsCode = entryData.Value<string>("ChartOfAccountsItemCode") ?? " ";
        //                    existingjournal.ChartOfAccountsCodeText = entryData.Value<string>("ChartOfAccountsItemCodeText") ?? " ";
        //                    existingjournal.DebitCreditCode = entryData.Value<string>("DebitCreditCode") ?? " ";
        //                    existingjournal.DebitCreditCodeText = entryData.Value<string>("DebitCreditCodeText") ?? " ";
        //                    existingjournal.LineItemCurrencyAmount = (decimal?)(entryData.Value<JToken>("LineItemCurrencyAmount")) ?? 0;
        //                    existingjournal.LineItemCurrencyCode = entryData.Value<string>("currencyCode") ?? " ";
        //                    existingjournal.LocalCurrencyAmount = (decimal?)(entryData.Value<JToken>("LocalCurrencyAmount")) ?? 0;
        //                    existingjournal.LocalCurrencyCode = entryData.Value<string>("currencyCode1") ?? " ";
        //                    existingjournal.ValuationQuantity = (decimal?)(entryData.Value<JToken>("ValuationQuantity")) ?? 0;
        //                    existingjournal.ValuationQuantityTypeCode = entryData.Value<string>("ValuationQuantityTypeCode") ?? " ";
        //                    existingjournal.ValuationQuantityTypeCodeText = entryData.Value<string>("ValuationQuantityTypeCodeText") ?? " ";
        //                    existingjournal.PostingDate = (DateTime?)(entryData.Value<JToken>("PostingDate")) ?? DateTime.MinValue;

        //                    this.taxcontext.PNLJournalItemContext.Add(existingjournal);
        //                } else
        //                {
        //                    existingjournal.ObjectID = ObjectID;
        //                    existingjournal.ChartOfAccountsCode = entryData.Value<string>("ChartOfAccountsItemCode") ?? " ";
        //                    existingjournal.ChartOfAccountsCodeText = entryData.Value<string>("ChartOfAccountsItemCodeText") ?? " ";
        //                    existingjournal.DebitCreditCode = entryData.Value<string>("DebitCreditCode") ?? " ";
        //                    existingjournal.DebitCreditCodeText = entryData.Value<string>("DebitCreditCodeText") ?? " ";
        //                    existingjournal.LineItemCurrencyAmount = (decimal?)(entryData.Value<JToken>("LineItemCurrencyAmount")) ?? 0;
        //                    existingjournal.LineItemCurrencyCode = entryData.Value<string>("currencyCode") ?? " ";
        //                    existingjournal.LocalCurrencyAmount = (decimal?)(entryData.Value<JToken>("LocalCurrencyAmount")) ?? 0;
        //                    existingjournal.LocalCurrencyCode = entryData.Value<string>("currencyCode1") ?? " ";
        //                    existingjournal.ValuationQuantity = (decimal?)(entryData.Value<JToken>("ValuationQuantity")) ?? 0;
        //                    existingjournal.ValuationQuantityTypeCode = entryData.Value<string>("ValuationQuantityTypeCode") ?? " ";
        //                    existingjournal.ValuationQuantityTypeCodeText = entryData.Value<string>("ValuationQuantityTypeCodeText") ?? " ";
        //                    existingjournal.PostingDate = (DateTime?)(entryData.Value<JToken>("PostingDate")) ?? DateTime.MinValue;

        //                    this.taxcontext.PNLJournalItemContext.Update(existingjournal);
        //                }
        //            }
        //            skipEntry = skipEntry + 100;
        //        }
        //        this.taxcontext.SaveChanges();

        //    }
        //}

        public string? getItemText_FromSalesOrder(string SalesOrderID, int retry = 3) {

            ReportContext context = this.taxcontext;
            // Dangerous
            string? result = null;
            Parameters param = new Parameters();

            string auth = Convert.ToBase64String(
                                Encoding.ASCII.GetBytes(
                                param.securityWorkcenter["Username"] + ":" +
                                param.securityWorkcenter["Password"]));

            string uriAPI = String.Format(param.uriAPI["ItemTextFromSalesOrder"], SalesOrderID);

            using (HttpClient client = new HttpClient()) {

                // Authorization 
                client.DefaultRequestHeaders
                      .Authorization = new System.Net.Http.Headers
                                            .AuthenticationHeaderValue
                                            ("Basic", auth);


                Task<HttpResponseMessage> responseTask = client.GetAsync(uriAPI);
                responseTask.Wait();

                int tried = 1;
                // Try severaltimes
                while (!responseTask.Result.IsSuccessStatusCode && tried <= retry) {
                    // Retry Part
                    responseTask = client.GetAsync(uriAPI);
                    responseTask.Wait();

                    tried++;
                }

                HttpResponseMessage httpresult = responseTask.Result;

                // After retried x times
                // Still failed throw exception
                if (!httpresult.IsSuccessStatusCode)
                {
                    throw new Exception("Failed to fetch data from OData service.");
                }

                Task<string> message = httpresult.Content.ReadAsStringAsync();
                message.Wait();

                string jsonRaw = message.Result;
                JObject jsonResponse = JObject.Parse(jsonRaw);
                JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

                // Strategy always pick first
                JObject SalesOrderEntry = (JObject)jsonEnumerableData.FirstOrDefault();
                if (SalesOrderEntry != null) {
                    JObject ItemEntry = (JObject)(SalesOrderEntry.SelectToken("Item") as JArray).FirstOrDefault();
                    if (ItemEntry != null) {
                        JObject ItemTextEntry = (JObject)(ItemEntry.SelectToken("ItemText") as JArray).FirstOrDefault();
                        if (ItemTextEntry != null) {
                            result = ItemTextEntry.Value<string?>("Text");
                        }
                    }
                }



                // Iteration HELL
                //foreach (JObject entryData in jsonEnumerableData) {
                //	foreach (JObject itemData in (JArray)entryData["Item"]) {
                //		foreach (JObject itemTextData in (JArray)itemData["ItemText"]) {
                //			if (result == null) {
                //				result = itemTextData.Value<string?>("Text");
                //			}
                //		}
                //	}
                //}
            }

            return result;
        }



        public JObject? getFullTextContent_FromSalesOrder(string SalesOrderID, int retry = 3) {
            // Will return serialize json
            //Creating empty json
            JObject jsonData = null;


            ReportContext context = this.taxcontext;
            // Dangerous
            //string? result = null;
            Parameters param = new Parameters();

            string auth = Convert.ToBase64String(
                                Encoding.ASCII.GetBytes(
                                param.securityWorkcenter["Username"] + ":" +
                                param.securityWorkcenter["Password"]));

            string uriAPI = String.Format(param.uriAPI["ItemTextFromSalesOrder"], SalesOrderID);

            using (HttpClient client = new HttpClient())
            {

                // Authorization 
                client.DefaultRequestHeaders
                      .Authorization = new System.Net.Http.Headers
                                            .AuthenticationHeaderValue
                                            ("Basic", auth);


                Task<HttpResponseMessage> responseTask = client.GetAsync(uriAPI);
                responseTask.Wait();

                int tried = 1;
                // Try severaltimes
                while (!responseTask.Result.IsSuccessStatusCode && tried <= retry)
                {
                    // Retry Part
                    responseTask = client.GetAsync(uriAPI);
                    responseTask.Wait();

                    tried++;
                }

                HttpResponseMessage httpresult = responseTask.Result;

                // After retried x times
                // Still failed throw exception
                if (!httpresult.IsSuccessStatusCode)
                {
                    throw new Exception("Failed to fetch data from OData service.");
                }

                Task<string> message = httpresult.Content.ReadAsStringAsync();
                message.Wait();

                string jsonRaw = message.Result;
                JObject jsonResponse = JObject.Parse(jsonRaw);
                JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

                // Strategy always pick first
                JObject SalesOrderEntry = (JObject)jsonEnumerableData.FirstOrDefault();
                if (SalesOrderEntry != null)
                {
                    JObject ItemEntry = (JObject)(SalesOrderEntry.SelectToken("Item") as JArray).FirstOrDefault();
                    if (ItemEntry != null)
                    {
                        JObject ItemTextEntry = (JObject)(ItemEntry.SelectToken("ItemText") as JArray).FirstOrDefault();
                        if (ItemTextEntry != null)
                        {
                            jsonData = ItemTextEntry;
                            //result = ItemTextEntry.Value<string?>("Text");
                        }
                    }
                }



                // Iteration HELL
                //foreach (JObject entryData in jsonEnumerableData) {
                //	foreach (JObject itemData in (JArray)entryData["Item"]) {
                //		foreach (JObject itemTextData in (JArray)itemData["ItemText"]) {
                //			if (result == null) {
                //				result = itemTextData.Value<string?>("Text");
                //			}
                //		}
                //	}
                //}
            }



            return jsonData;
        }
    }



}
