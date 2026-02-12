using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System;
using System.Globalization;
using System.Linq;

namespace APPRPOE.Controllers
{
    public class MonetaryController : Controller
    {
        // GET action method for displaying the "AddMonetary" view
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        public IActionResult AddMonetary()
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            //Getting the last TotalReceived value from the last donation (Troeslen & Japikse, 2021)
            var availableMonetary = POE.ApprMonetaryDonations
                .OrderByDescending(d => d.Date)
                .Select(d => d.totalmonetary)
                .FirstOrDefault();

            //Add the lastTotalReceived value to a ViewBag
            ViewBag.AvailableMonetary = availableMonetary;
            return View();
        }

        // POST action method for handling the submission of a new monetary donation
        [HttpPost]
        public IActionResult AddMonetary(ApprMonetaryDonation donation)
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Parse the date string back to a DateTime
            donation.Date = DateTime.ParseExact(donation.Date.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture);

            try
            {
                if (donation.FullName == null || donation.Date == null || donation.Amount == 0)
                {
                    ViewBag.Error = "Please enter all fields";
                    

                    //Getting the last TotalReceived value from the last donation (Troeslen & Japikse, 2021)
                    var availableMonetary = POE.ApprMonetaryDonations
                        .OrderByDescending(d => d.Date)
                        .Select(d => d.totalmonetary)
                        .FirstOrDefault();

                    //Add the lastTotalReceived value to a ViewBag
                    ViewBag.AvailableMonetary = availableMonetary;

                    return View();
                }
                else
                {
                    bool isAnonymous = donation.FullName == "Anonymous";

                    // Calculate the new total received by adding the new donation's amount to the existing total.
                    int existingTotal = POE.ApprMonetaryDonations.Sum(d => d.totalmonetary);
                    int newMonetaryTotal = existingTotal + donation.Amount;

                   


                    ApprMonetaryDonation m = new ApprMonetaryDonation()
                    {
                        FullName = donation.FullName,
                        Date = donation.Date,
                        Amount = donation.Amount,
                        totalmonetary = newMonetaryTotal
                    };
                    POE.ApprMonetaryDonations.Add(m);
                    
                    //Getting the last TotalReceived value from the last donation (Troeslen & Japikse, 2021)
                    var availableMonetary = POE.ApprMonetaryDonations
                        .OrderByDescending(d => d.Date)
                        .Select(d => d.totalmonetary)
                        .FirstOrDefault();

                    //Add the lastTotalReceived value to a ViewBag
                    ViewBag.AvailableMonetary = availableMonetary;

                   
                    POE.SaveChanges();

                    return RedirectToAction("ViewMonetary");
                }
            }
            catch
            {
                ViewBag.Error = "Monetary Donation already in the database";
                var availableMonetary = POE.ApprMonetaryDonations
             .OrderByDescending(d => d.Date)
             .Select(d => d.totalmonetary)
             .FirstOrDefault();

                //Add the lastTotalReceived value to a ViewBag
                ViewBag.AvailableMonetary = availableMonetary;
                return View();
               
            }
        }

        // GET action method for updating a monetary donation
        //(Troeslen & Japikse, 2021)
        public IActionResult UpdateMonetary(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            ApprMonetaryDonation apprmonetarydonations = POE.ApprMonetaryDonations.Where(e => e.DonationId == id).Single();
            return View(apprmonetarydonations);
        }

        // POST action method for updating a monetary donation
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult UpdateMonetary(ApprMonetaryDonation m)
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            POE.Update(m);
            POE.SaveChanges();
            return RedirectToAction("ViewMonetary", "Monetary");
        }

        // GET action method for viewing the list of monetary donations
        //(Troeslen & Japikse, 2021)
        public IActionResult ViewMonetary()
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            
            //Getting the last TotalReceived value from the last donation (Troeslen & Japikse, 2021)
            var availableMonetary = POE.ApprMonetaryDonations
                .OrderByDescending(d => d.Date)
                .Select(d => d.totalmonetary)
                .FirstOrDefault();

            //Add the lastTotalReceived value to a ViewBag
            ViewBag.AvailableMonetary = availableMonetary;

           

            return View(POE.ApprMonetaryDonations);
        }

        // GET action method for deleting a monetary donation
        public IActionResult DeleteMonetary(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            ApprMonetaryDonation apprMonetaryDonations = POE.ApprMonetaryDonations.Where(e => e.DonationId == id).Single();
            return View(apprMonetaryDonations);
        }

        // POST action method for deleting a monetary donation
        [HttpPost]
        public IActionResult DeleteMonetary(ApprMonetaryDonation m)
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            POE.Remove(m);
            POE.SaveChanges();
            return RedirectToAction("ViewMonetary", "Monetary");
        }

        // GET action method for viewing monetary donation details
        public IActionResult MonetaryDetails(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            ApprMonetaryDonation apprmonetarydonation = POE.ApprMonetaryDonations.Where(e => e.DonationId == id).Single();
            return View(apprmonetarydonation);
        }

        // POST action method for deleting a monetary donation (from monetary donation details view)
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult MonetaryDetails(ApprMonetaryDonation m)
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            POE.Remove(m);
            POE.SaveChanges();
            return RedirectToAction("ViewMonetary", "Monetary");
        }
    }
}
