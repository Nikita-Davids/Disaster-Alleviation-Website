using APPRPOE.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

namespace APPRPOE.Controllers
{
    public class AdminController : Controller
    {
        // Action method for the Admin Home page
        //(Troeslen & Japikse, 2021)
        //(W3schools,2023)
        //(The IIE, 2022)
        public IActionResult AdminHome()
        {
            // Create an instance of the database context
            APPRPOENikitaContext POE = new APPRPOENikitaContext();

            // Return the view with a list of ApprAdmins from the database
            return View(POE.ApprAdmins);
        }

        
        public IActionResult RegAdmin()
        {
            return View();
        }
        //(The IIE, 2022)
        //(Troeslen & Japikse, 2021)
        // HTTP POST action method for registering a new admin
        [HttpPost]
        public IActionResult RegAdmin(ApprAdmin admin)
        {
            try
            {
                // Hash the admin's password
                string hashed = hashPassword(admin.Password);

                // Check if username or password is empty
                if (admin.Username == "" || hashed == "")
                {
                    ViewBag.Error = "Please enter all fields before registering";
                    return View();
                }
                else
                {
                    // Create an instance of the database context
                    APPRPOENikitaContext Poe = new APPRPOENikitaContext();

                    // Set the password to the hashed value
                    admin.Password = hashed;

                    // Add the admin to the database and save changes
                    Poe.ApprAdmins.Add(admin);
                    Poe.SaveChanges();

                    // Redirect to the AdminLogin action
                    return RedirectToAction("AdminHome,Admin");
                }
            }
            catch
            {
                ViewBag.Error = "User already in the database, please login";
                return View();
            }
        }
        //(Troeslen & Japikse, 2021)
        // Action method for the Admin Login page
        public IActionResult AdminLogin()
        {
            return View();
        }
        //(Troeslen & Japikse, 2021)
        // HTTP POST action method for Admin Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminLogin(ApprAdmin admin)
        {
            try
            {
                // Hash the admin's password
                string hashed = hashPassword(admin.Password);

                
                APPRPOENikitaContext Poe = new APPRPOENikitaContext();

                // Query the database to find an admin with the provided username and hashed password
                var detail = Poe.ApprAdmins.Where(ur => ur.Username.Equals(admin.Username)
                    && ur.Password.Equals(hashPassword(admin.Password))).FirstOrDefault();

                // If an admin with the provided credentials is found, redirect to AdminHome
                if (detail != null)
                {
                    return RedirectToAction("AdminHome", "Admin");
                }
                //error handling 
                else
                {
                    ViewBag.Error = "User does not exist, please register or check credentials";
                }
            }
            catch
            {
                ViewBag.Error = "User already in the database";
            }
            return View();
        }

     


        //(Troeslen & Japikse, 2021)
        // Hashing of the password for storage in the database
        public static string hashPassword(string Password)
        {
            SHA1CryptoServiceProvider sha1 = new SHA1CryptoServiceProvider();

            // Convert the password to bytes and compute the hash
            byte[] Password_bytes = Encoding.ASCII.GetBytes(Password);
            byte[] encrypted_bytes = sha1.ComputeHash(Password_bytes);

            // Convert the hashed bytes to a base64 string
            return Convert.ToBase64String(encrypted_bytes);
        }
    }
}
