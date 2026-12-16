// System
global using System.ComponentModel.DataAnnotations;
global using System.Net;
global using System.Security.Claims;
global using System.Text;

// Microsoft
global using Microsoft.Data.Sqlite;
global using Microsoft.EntityFrameworkCore;

// Third-Party Packages
global using FluentResults;
global using FluentValidation;
global using Xunit;

// GymMe: Core & Infrastructure
global using GymMe;
global using GymMe.Helpers;
global using GymMe.Data;
global using GymMe.Extensions;
global using GymMe.GlobalExceptionHandler;
global using GymMe.GlobalValidator;
global using GymMe.Tests.Helpers;
global using GymMe.Infrastructures;
global using GymMe.Models;
global using GymMe.BackgroundServices;

// GymMe.Features: Accounts
global using GymMe.Features.Accounts.Login;
global using GymMe.Features.Accounts.RegisterAndCreateMember;
global using GymMe.Features.Accounts.RegisterMember;
global using GymMe.Features.Accounts.RegisterTrainer;

// GymMe.Features: GymPlans
global using GymMe.Features.GymPlans.CreatePlan;
global using GymMe.Features.GymPlans.DeletePlan;
global using GymMe.Features.GymPlans.GetAllPlans;
global using GymMe.Features.GymPlans.GetPlan;
global using GymMe.Features.GymPlans.MigrateAndDeletePlan;
global using GymMe.Features.GymPlans.UpdatePlan;

// GymMe.Features: Members
global using GymMe.Features.Members.CreateMember;
global using GymMe.Features.Members.DeleteMember;
global using GymMe.Features.Members.GetAllMembers;
global using GymMe.Features.Members.GetMember;
global using GymMe.Features.Members.UpdateMember;

// GymMe.Features: Memberships
global using GymMe.Features.Memberships.CreateMembership;
global using GymMe.Features.Memberships.DeleteMembership;
global using GymMe.Features.Memberships.GetMembership;
global using GymMe.Features.Memberships.UpdateMembership;

// GymMe.Features: TrainingSessions
global using GymMe.Features.TrainingSessions.CreateTrainingSession;
global using GymMe.Features.TrainingSessions.GetTrainingSession;
global using GymMe.Features.TrainingSessions.GetAllTrainingSessions;
global using GymMe.Features.TrainingSessions.DeleteTrainingSession;
global using GymMe.Features.TrainingSessions.UpdateTrainingSession;

// GymMe.Features: MyProfile
global using GymMe.Features.MyProfile.GetMyProfile;

