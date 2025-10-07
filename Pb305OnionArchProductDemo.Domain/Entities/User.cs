using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pb305OnionArchProductDemo.Domain.Entities;

// Ensure the User class inherits from IdentityUser to resolve the CS0311 error
public class User : IdentityUser
{
    public DateTime CreatedAt { get; set; }
}