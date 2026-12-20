// System
global using System.ComponentModel.DataAnnotations;
global using System.IdentityModel.Tokens.Jwt;
global using System.Net;
global using System.Security.Claims;
global using System.Text;
global using System.Threading.RateLimiting;
global using JwtRegisteredClaimNames = System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames;

// Microsoft & ASP.NET Core
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.OutputCaching;
global using Microsoft.AspNetCore.Diagnostics;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;
global using Microsoft.IdentityModel.Tokens;
global using Microsoft.OpenApi;
global using Microsoft.Extensions.Diagnostics.HealthChecks;
global using Microsoft.AspNetCore.Diagnostics.HealthChecks;

// Third-Party Packages
global using FluentResults;
global using FluentValidation;
global using HealthChecks.UI.Client;

// GymMe Core & Infrastructure
global using GymMe;
global using GymMe.Data;
global using GymMe.Extensions;
global using GymMe.GlobalExceptionHandler;
global using GymMe.GlobalValidator;
global using GymMe.GlobalIdempotencyFilter;
global using GymMe.Helpers;
global using GymMe.Models;
global using GymMe.Infrastructures;
global using GymMe.BackgroundServices;

// Features: Accounts
global using GymMe.Features.Accounts.Login;
global using GymMe.Features.Accounts.RegisterAndCreateMember;
global using GymMe.Features.Accounts.RegisterMember;
global using GymMe.Features.Accounts.RegisterTrainer;

// Features: GymPlans
global using GymMe.Features.GymPlans.CreatePlan;
global using GymMe.Features.GymPlans.DeletePlan;
global using GymMe.Features.GymPlans.GetAllPlans;
global using GymMe.Features.GymPlans.GetPlan;
global using GymMe.Features.GymPlans.MigrateAndDeletePlan;
global using GymMe.Features.GymPlans.UpdatePlan;

// Features: HealthChecks
global using GymMe.Features.HealthChecks;

// Features: Members
global using GymMe.Features.Members.CreateMember;
global using GymMe.Features.Members.DeleteMember;
global using GymMe.Features.Members.GetAllMembers;
global using GymMe.Features.Members.GetMember;
global using GymMe.Features.Members.UpdateMember;

// Features: Memberships
global using GymMe.Features.Memberships.CreateMembership;
global using GymMe.Features.Memberships.DeleteMembership;
global using GymMe.Features.Memberships.GetMembership;
global using GymMe.Features.Memberships.GetAllMembership;
global using GymMe.Features.Memberships.UpdateMembership;

// Features: TrainingSessions
global using GymMe.Features.TrainingSessions.CreateTrainingSession;
global using GymMe.Features.TrainingSessions.GetTrainingSession;
global using GymMe.Features.TrainingSessions.GetAllTrainingSessions;
global using GymMe.Features.TrainingSessions.DeleteTrainingSession;
global using GymMe.Features.TrainingSessions.UpdateTrainingSession;

// Features: MyProfile
global using GymMe.Features.MyProfile.GetMyProfile;
