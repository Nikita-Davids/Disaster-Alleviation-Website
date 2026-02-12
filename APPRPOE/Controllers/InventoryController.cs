using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using System;
using System.Linq;

namespace APPRPOE.Controllers
{
    public class InventoryController : Controller
    {
        // GET action method for displaying the "AddInventory" view
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        public IActionResult AddInventory()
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

        // POST action method for handling the submission of a new inventory item
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult AddInventory(ApprInventory inventory)
        {
            try
            {
                APPRPOENikitaContext POE = new APPRPOENikitaContext();

                if (ModelState.IsValid)
                {
                    // Check if required fields are empty
                    if (string.IsNullOrEmpty(inventory.goodsInventory) || inventory.kg == 0 || inventory.date == null || inventory.purchaseAmount == 0)
                    {
                        ViewBag.Error = "Please enter all fields";

                        var availableMonetary = POE.ApprMonetaryDonations
                            .OrderByDescending(d => d.Date)
                            .Select(d => d.totalmonetary)
                            .FirstOrDefault();

                        //Add the lastTotalReceived value to a ViewBag
                        ViewBag.AvailableMonetary = availableMonetary;
                        return View();
                    }

                    // Create a new inventory object
                    ApprInventory m = new ApprInventory()
                    {
                        goodsInventory = inventory.goodsInventory,
                        kg = inventory.kg,
                        date = inventory.date,
                        purchaseAmount = inventory.purchaseAmount
                    };

                    // Add the inventory to the context
                    POE.ApprInventory.Add(m);

                    // Calculate the total received for the user for inventory purchase
                    var totalReceivedForInventory = POE.ApprMonetaryDonations
                        .OrderByDescending(d => d.Date)
                        .Select(d => d.totalmonetary)
                        .FirstOrDefault();

                    // Check if there is enough money available for the purchase
                    if (totalReceivedForInventory < inventory.purchaseAmount)
                    {
                        ViewBag.Error = "Insufficient funds to make purchase.";
                        var availableMonetary = POE.ApprMonetaryDonations
                            .OrderByDescending(d => d.Date)
                            .Select(d => d.totalmonetary)
                            .FirstOrDefault();
                        ViewBag.AvailableMonetary = availableMonetary;
                        return View();
                    }

                    // Find the last donation for the current user
                    var availableAmount = POE.ApprMonetaryDonations
                        .OrderByDescending(d => d.DonationId)
                        .FirstOrDefault();

                    if (availableAmount != null && inventory.purchaseAmount > 0)
                    {
                        var amountToDeduct = availableAmount.totalmonetary < inventory.purchaseAmount ? availableAmount.totalmonetary : inventory.purchaseAmount;
                        availableAmount.totalmonetary -= amountToDeduct;
                        inventory.purchaseAmount -= amountToDeduct;
                    }

                    // Save changes to the context
                    POE.SaveChanges();

                    // Redirect to the "ViewInventory" action if everything is successful
                    return RedirectToAction("ViewInventory");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                APPRPOENikitaContext POE = new APPRPOENikitaContext();
                var availableMonetary = POE.ApprMonetaryDonations
                    .OrderByDescending(d => d.Date)
                    .Select(d => d.totalmonetary)
                    .FirstOrDefault();

                //Add the lastTotalReceived value to a ViewBag
                ViewBag.AvailableMonetary = availableMonetary;
            }

            // If there are validation errors or an exception, return to the AddInventory view
            return View();
        }


        // GET action method for viewing inventory item details
        //(Troeslen & Japikse, 2021)
        public IActionResult InventoryDetails(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the inventory item with the given ID
            ApprInventory apprInventorys = POE.ApprInventory.Where(e => e.inventoryID == id).Single();
            return View(apprInventorys);
        }

        // POST action method for deleting an inventory item (from inventory item details view)
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult InventoryDetails(ApprInventory inventory)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Remove the inventory item and save changes
            POE.Remove(inventory);
            POE.SaveChanges();

            // Redirect to the "ViewInventory" action in the "Inventory" controller
            return RedirectToAction("ViewInventory", "Inventory");
        }

        // GET action method for viewing the list of inventory items
        public IActionResult ViewInventory()
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            //Getting the last TotalReceived value from the last donation (Troeslen & Japikse, 2021)
            var availableMonetary = POE.ApprMonetaryDonations
                .OrderByDescending(d => d.Date)
                .Select(d => d.totalmonetary)
                .FirstOrDefault();

            //Add the lastTotalReceived value to a ViewBag
            ViewBag.AvailableMonetary = availableMonetary;

            return View(POE.ApprInventory);
        }
    }
}
