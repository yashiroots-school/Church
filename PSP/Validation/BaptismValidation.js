$(document).ready(function () {
    
    $("#btnSubmit").on("click", function (event) {
        event.preventDefault(); 

        // Clear previous validation errors
        $(".form-group").removeClass("has-error");
        $(".form-control").removeClass("input-error");

        // Flag to check if the form is valid
        var isValid = true;

        // Array of required fields
        var requiredFields = [
            "#txtNo",
            "#txtName",
            "#txtSex",
            "#txtDOB",
            "#txtDOBaptism",
            "#txtFatherName",
            "#txtMotherName",
            "#txtOccupation", // Parent's Residence
            "#txtSurname", // Mother Tongue
            "#txtAge",
            "#txtPlaceOfBirth",
            "#txtGodFather",
            "#txtGodMother",
            "#txtMinister",
            "#txtFatherSurName" // Sakrament dropdown
        ];

        // Validate each required field
        $(requiredFields).each(function () {
            var field = $(this);
            if (field.val().trim() === "" || (field.is("select") && field.val() === "")) {
                field.closest(".form-group").addClass("has-error");
                field.addClass("input-error");
                isValid = false;
            }
        });

        // If form is valid, call OnAddNewBaptism function
        if (isValid) {
            OnAddNewBaptism(); // Call your function to handle the form submission
        } else {
            alert("Please fill in all required fields.");
        }
    });
});
