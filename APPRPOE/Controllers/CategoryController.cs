using APPRPOE.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace APPRPOE.Controllers
{
    public class CategoryController : Controller
    {
      
        // Action method for displaying the "AddCategory" view
        //(Troeslen & Japikse, 2021)
        //(W3schools,2023)
        //(The IIE, 2022)
        public IActionResult AddCategory()
        {
            return View();
        }
        //(Troeslen & Japikse, 2021)
        // HTTP POST action method for adding a new category
        [HttpPost]
        public IActionResult AddCategory(ApprCategory cat)
        {
            try
            {
                // Check if required fields are empty
                if (cat.CategoryNames == "" || cat.Username == "")
                {
                    ViewBag.Error = "Please enter all fields before adding a category";
                    return View();
                }
                else
                {
                    // Create an instance of the database context
                    APPRPOENikitaContext POE = new APPRPOENikitaContext();

                    // Add the new category to the database and save changes
                    POE.ApprCategories.Add(cat);
                    POE.SaveChanges();

                    // Redirect to the "ViewCategory" action in the "Category" controller
                    return RedirectToAction("ViewCategory", "Category");
                }
            }
            catch
            {
                ViewBag.Error = "Category already found";
                return View();
            }
        }
        //(Troeslen & Japikse, 2021)
        // Action method for displaying the "UpdateCategory" view
        public IActionResult UpdateCategory(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the category with the given ID
            ApprCategory apprcategory = POE.ApprCategories.Where(e => e.CategoriesId == id).Single();
            return View(apprcategory);
        }
        //(Troeslen & Japikse, 2021)
        // HTTP POST action method for updating a category
        [HttpPost]
        public IActionResult UpdateCategory(ApprCategory cat)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Update the category and save changes
            POE.Update(cat);
            POE.SaveChanges();

            // Redirect to the "ViewCategory" action in the "Category" controller
            return RedirectToAction("ViewCategory", "Category");
        }
        //(Troeslen & Japikse, 2021)
        // Action method for displaying the list of categories
        public IActionResult ViewCategory()
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Return the view with a list of ApprCategories from the database
            return View(POE.ApprCategories);
        }
        //(Troeslen & Japikse, 2021)
        // Action method for displaying the "DeleteCategory" view
        public IActionResult DeleteCategory(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            // Create an instance of the database context
            APPRPOENikitaContext Poe = new APPRPOENikitaContext();

            // Retrieve the category with the given ID
            ApprCategory ApprCategories = Poe.ApprCategories.Where(e => e.CategoriesId == id).Single();
            return View(ApprCategories);
        }
        //(Troeslen & Japikse, 2021)
        // HTTP POST action method for deleting a category
        [HttpPost]
        public IActionResult DeleteCategory(ApprCategory cat)
        {
            // Create an instance of the database context
            APPRPOENikitaContext Poe = new APPRPOENikitaContext();

            // Remove the category and save changes
            Poe.Remove(cat);
            Poe.SaveChanges();

            // Redirect to the "ViewCategory" action in the "Category" controller
            return RedirectToAction("ViewCategory", "Category");
        }
        //(Troeslen & Japikse, 2021)
        // Action method for displaying category details
        public IActionResult CategoryDetails(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Retrieve the category with the given ID
            ApprCategory apprcategory = POE.ApprCategories.Where(e => e.CategoriesId == id).Single();
            return View(apprcategory);
        }
        //(Troeslen & Japikse, 2021)
        // HTTP POST action method for deleting a category (from category details view)
        [HttpPost]
        public IActionResult CategoryDetails(ApprCategory cat)
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Remove the category and save changes
            POE.Remove(cat);
            POE.SaveChanges();

            // Redirect to the "ViewCategory" action in the "Category" controller
            return RedirectToAction("ViewCategory", "Category");
        }
    }
}
