using BloodDonationSystem.DAL;
using BloodDonationSystem.Models;
using BloodDonationSystem.Utils;
using System;
using System.Collections.Generic;

namespace BloodDonationSystem.BLL
{
	public class EmergencyService
	{
		private readonly EmergencyRepository _repo;
		private readonly DonorRepository _donorRepo;

		public EmergencyService(EmergencyRepository repo, DonorRepository donorRepo)
		{
			_repo = repo;
			_donorRepo = donorRepo;
		}

		public int Create(EmergencyRequest e)
		{
			if (!Validator.IsNotEmpty(e.PatientName)) throw new ArgumentException("Patient name required");
			if (!Validator.IsValidBloodGroup(e.BloodGroup)) throw new ArgumentException("Invalid blood group");
			if (!Validator.IsNotEmpty(e.City)) throw new ArgumentException("City required");
			if (e.UnitsNeeded < 1) e.UnitsNeeded = 1;
			return _repo.Insert(e);
		}

		public List<EmergencyRequest> GetAll() => _repo.GetAll();

		public List<EmergencyRequest> GetPendingForDonor(int donorId)
		{
			var donor = _donorRepo.GetById(donorId);
			if (donor == null || !donor.Availability)
				return new List<EmergencyRequest>();
			return _repo.GetPendingForDonor(donor.BloodGroup, donor.City);
		}

		public List<EmergencyRequest> GetAcceptedByDonor(int donorId) =>
			_repo.GetAcceptedByDonor(donorId);

		/// <summary>Defensive accept with concurrency control</summary>
		public bool AcceptRequest(int requestId, int donorId)
		{
			var donor = _donorRepo.GetById(donorId);
			if (donor == null) throw new ArgumentException("Donor not found");
			if (!donor.Availability) throw new ArgumentException("You are unavailable. Toggle availability ON first.");

			var request = _repo.GetById(requestId);
			if (request == null) throw new ArgumentException("Request not found");
			if (request.Status != "Pending") return false;

			if (request.BloodGroup != donor.BloodGroup)
				throw new ArgumentException("Blood group mismatch");

			return _repo.AcceptRequest(requestId, donorId);
		}

		public int MarkCompleted(int requestId) => _repo.MarkCompleted(requestId);
		public EmergencyRequest GetById(int id) => _repo.GetById(id);
	}
}