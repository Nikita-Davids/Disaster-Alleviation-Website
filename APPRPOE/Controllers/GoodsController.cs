using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace APPRPOE.Controllers
{
    public class GoodsController : Controller
    {
        // GET action method for displaying the "AddGoods" view
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        public IActionResult AddGoods()
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve a list of categories from the database and create SelectListItem objects
            List<SelectListItem> categories = POE.ApprCategories
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryNames,
                    Text = c.CategoryNames
                })
                .ToList();

            ViewBag.Categories = categories;

            return View();
        }

        // POST action method for adding a new goods donation
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult AddGoods(ApprGoodsDonation goods)
        {
            if (!ModelState.IsValid)
            {
                // ModelState validation failed; return to the form with validation errors
                return View(goods);
            }

            try
            {
                APPRPOENikitaContext POE = new APPRPOENikitaContext();

                // Parse the date string back to a DateTime
                goods.Date = DateTime.ParseExact(goods.Date.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture);

                // Check if a goods donation with the same name and number of items already exists
                var existingGoods = POE.ApprGoodsDonations.FirstOrDefault(g =>
                    g.FullName == goods.FullName);

                if (existingGoods != null)
                {
                    // If goods with the same name and number of items exist, increment the quantity
                    existingGoods.NumberOfItems += goods.NumberOfItems;
                    existingGoods.Description = goods.Description; // Update other properties as needed
                                                                   // You can add more properties to update here as per your requirements
                }
                else
                {
                    // If no goods with the same name and number of items exist, add the new goods donation
                    POE.ApprGoodsDonations.Add(goods);
                }

                // Save changes to the database
                POE.SaveChanges();

                return RedirectToAction("ViewGoods");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred while adding/updating the goods: " + ex.Message;
                return View(goods);
            }
        }

        // GET action method for updating goods
        //(Troeslen & Japikse, 2021)
        public IActionResult UpdateGoods(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            ApprGoodsDonation apprgoodsdonations = POE.ApprGoodsDonations.Where(e => e.GoodsId == id).Single();
            return View(apprgoodsdonations);
        }

        // POST action method for updating goods
        [HttpPost]
        public IActionResult UpdateGoods(ApprGoodsDonation goods)
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            POE.Update(goods);
            POE.SaveChanges();

            return RedirectToAction("ViewGoods", "Goods");
        }

        // GET action method for viewing goods
        //(Troeslen & Japikse, 2021)
        public IActionResult ViewGoods()
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            return View(POE.ApprGoodsDonations);
        }

        // GET action method for deleting goods
        public IActionResult DeleteGoods(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            ApprGoodsDonation apprgoodsdonations = POE.ApprGoodsDonations.Where(e => e.GoodsId == id).Single();
            return View(apprgoodsdonations);
        }

        // POST action method for deleting goods
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult DeleteGoods(ApprGoodsDonation goods)
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            POE.Remove(goods);
            POE.SaveChanges();
            return RedirectToAction("ViewGoods", "Goods");
        }

        // GET action method for viewing goods details
        public IActionResult GoodDetails(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            ApprGoodsDonation apprgoodsdonations = POE.ApprGoodsDonations.Where(e => e.GoodsId == id).Single();
            return View(apprgoodsdonations);
        }

        // POST action method for deleting goods (from goods details view)
        //(Troeslen & Japikse, 2021)
        [HttpPost]
        public IActionResult GoodDetails(ApprGoodsDonation goods)
        {
            APPRPOENikitaContext POE = new APPRPOENikitaContext();
            POE.Remove(goods);
            POE.SaveChanges();
            return RedirectToAction("ViewGoods", "Goods");
        }
    }
}
