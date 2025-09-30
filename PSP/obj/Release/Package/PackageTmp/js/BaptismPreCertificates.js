function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}


function getParameterByName(name) {
    var regex = new RegExp('[?&]' + name + '=([^&#]*)');
    var results = regex.exec(window.location.search);
    return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
}

$(function () {
    var RegBaptismNo = getParameterByName("RegBaptismNo");
    var chruchName = getParameterByName("C");

    console.log("RegBaptismNo:", RegBaptismNo); // Debugging output
    console.log("chruchName:", chruchName); // Debugging output

    if (RegBaptismNo && chruchName) {
        GetBaptismData(chruchName, RegBaptismNo);
    } else {
        console.log("Parameters are missing.");
    }
});



function GetBaptismData(chruchName, RegBaptismNo) {
    $.ajax({
        type: 'POST',
        url: 'GetBaptismPreCertificateRecordsByChurch',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf-8',
        data: JSON.stringify({ chruchName: chruchName, baptismNumber: RegBaptismNo }),
        success: function (result) {
            console.log(result);
           // alert('Test')
            if (result != null && result.message != null && Array.isArray(result.message)) {
                var languageMap = {
                    "1": "Tamil",
                    "2": "Kannada",
                    "3": "Hindi Rajnut",
                    "4": "Malayalam",
                    "5": "Telugu",
                    "6": "English",
                    "7": "Marathi",
                    "8": "Mangalorian",
                    "9": "Goans",
                    "10": "Konkani"
                };

                result.message.forEach(item => {
                    var getValue = (value) => value ? value : ''; // Helper function to handle null or undefined values

                    var nameWithColon = getValue(item.Name);
                    var No = getValue(item.ID);
                    var DOBaptismStr = (getValue(item.DOBaptismStr));
                    var DOBStr = (getValue(item.DOBStr));
                    var Age = getValue(item.Age);
                    var PlaceOfBirth = getValue(item.PlaceOfBirth);
                    var Surname = getValue(item.Surname);
                    var Sex = getValue(item.Sex);
                    var FatherName = getValue(item.FatherName);
                    var FatherSurName = getValue(item.FatherSurName);
                    var MotherName = getValue(item.MotherName);
                    var MotherSurName = getValue(item.MotherSurName);
                    var Nationality = getValue(item.Nationality);
                    var Domicile = getValue(item.Domicile);
                    var FOccupation = getValue(item.FOccupation);
                    var GodFather = getValue(item.GodFather);   
                    var GodMother = getValue(item.GodMother);
                    var PlaceofBaptism = getValue(item.PlaceofBaptism);
                    var Minister = getValue(item.Minister);
                    var Remark1 = getValue(item.Remark1);
                    var BaptismCountry = languageMap[getValue(item.MotherTongue)] || "Unknown";
                    var Conformation = (getValue(item.ConfirmationDateStr));
                    var MOD = (getValue(item.MarriageDateStr));
                    var ConformationPls = getValue(item.ConfirmationPlace);
                    var PlaceofMarriage = getValue(item.MarriagePlace);
                    var Spouse = getValue(item.Spouse);
                   
                    function formatDate(jsonDate) {
                        if (!jsonDate) return '';
                        var timestamp = jsonDate.replace(/\/Date\((-?\d+)\)\//, '$1');
                        var date = new Date(parseInt(timestamp));
                        return ("0" + date.getDate()).slice(-2) + "/" +
                            ("0" + (date.getMonth() + 1)).slice(-2) + "/" +
                            date.getFullYear();
                    }

                    // Set values to HTML elements dynamically
                    $("#txtNo").html(No);
                    $("#txtDOBaptism").html(DOBaptismStr);
                    $("#txtDOB").html(DOBStr);
                    $("#txtAge").html(Age);
                    $("#txtPlaceOfBirth").html(PlaceOfBirth);
                    $("#txtName").html(nameWithColon);
                    $("#txtSurname").html(Surname);
                    $("#txtSex").html(Sex);
                    $("#txtFatherName").html(FatherName);
                    $("#txtFatherSurName").html(FatherSurName);
                    $("#txtMotherName").html(MotherName);
                    $("#txtMotherSurName").html(MotherSurName);
                    $("#txtNationality").html(Nationality);
                    $("#txtDomicile").html(Domicile);
                    $("#txtOccupation").html(FOccupation);
                    $("#txtGodFather").html(GodFather);
                    $("#txtGodMother").html(GodMother);
                    $("#txtPlaceofBaptism").html(PlaceofBaptism);
                    $("#txtMinister").html(Minister);
                    $("#txtRemark").html(Remark1);
                    $("#txtMotherTongue").html(BaptismCountry);
                    $("#txtConformation").html(Conformation);
                    $("#txtConformationpls").html(ConformationPls);
                    $("#txtSpouse").html(Spouse);
                    $("#txtMOD").html(MOD);
                    $("#txtPlaceMarriage").html(PlaceofMarriage);
                });
            }

            //if (result != null && Array.isArray(result.message)) {
            //    // Extract and format values
            //    var getValue = (value) => value ? value : ''; // Helper function to handle null or undefined values

            //    var nameWithColon = result.message.Name;//getValue(result.message.FirstName) + " " + getValue(result.message.LastName);
            //    var No = getValue(result.message.RegBaptismNo);
            //    var DOBaptismStr = formatDate(getValue(result.message.DateofBaptism));
            //    var DOBStr = formatDate(getValue(result.message.DOB));
            //    var Age = getValue(result.message.Age);
            //    var PlaceOfBirth = getValue(result.message.PlaceOfBirth);
            //    var Surname = getValue(result.message.Surname);
            //    var Sex = getValue(result.message.Gender);
            //    var FatherName = getValue(result.message.FatherName);
            //    var FatherSurName = getValue(result.message.FatherSurName);
            //    var MotherName = getValue(result.message.MotherName);
            //    var MotherSurName = getValue(result.message.MotherSurName);
            //    var Nationality = getValue(result.message.Nationality);
            //    var Domicile = getValue(result.message.Domicile);
            //    var Occupation = getValue(result.message.Occupation);
            //    var GodFather = getValue(result.message.GodParent1);
            //    var GodMother = getValue(result.message.GodParent2);
            //    var PlaceofBaptism = getValue(result.message.PlaceofBaptism);
            //    var Minister = getValue(result.message.Minister);
            //    var Remark1 = getValue(result.message.Remark1);
            //    var MotherTongue = getValue(result.message.MotherTongue);
            //    var Conformation = '';
            //    if (result.message.ConfirmationDate != null || result.message.ConfirmationDate != null) {
            //         Conformation = formatDate(getValue(result.message.ConfirmationDate));
            //    }
               
            //    var ConformationPls = getValue(result.message.ConfirmationPlace);
            //    var MOD = '';
            //    if (result.message.MarriageDate != null || result.message.MarriageDate != null) {
            //        MOD = formatDate(getValue(result.message.MarriageDate));
            //    }
            //    //var MOD = formatDate(getValue(result.message.MarriageDate));
            //    var PlaceofMarriage = getValue(result.message.MarriagePlace);
            //    var Spouse = getValue(result.message.Spouse);
            //    var BaptismCountry = getValue(result.message.BaptismCountry);
            //    var FOccupation = getValue(result.message.FOccupation);


            //    var languageMap = {
            //        "1": "Tamil",
            //        "2": "Kannada",
            //        "3": "Hindi Rajnut",
            //        "4": "Malayalam",
            //        "5": "Telugu",
            //        "6": "English",
            //        "7": "Marathi",
            //        "8": "Mangalorian",
            //        "9": "Goans",
            //        "10": "Konkani"
            //    };

            //    var BaptismCountry = languageMap[BaptismCountry] || "Unknown"; // Default to "Unknown" if not found
            //    function formatDate(jsonDate) {
            //        // Extract the timestamp from the JSON date
            //        var timestamp = jsonDate.replace(/\/Date\((-?\d+)\)\//, '$1');

            //        // Convert timestamp to a Date object
            //        var date = new Date(parseInt(timestamp));

            //        // Format date to dd/MM/yyyy
            //        var formattedDate = ("0" + date.getDate()).slice(-2) + "/" +
            //            ("0" + (date.getMonth() + 1)).slice(-2) + "/" +
            //            date.getFullYear();

            //        return formattedDate;
            //    }

            //    //function formatDate(date) {
            //    //    if (!date) return '';
            //    //    var dt = new Date(parseInt(date.replace(/\/Date\((\d+)\)\/$/, '$1')));
            //    //    return dt;//.toISOString().split('T')[0];
            //    //}

            //    // Set values to HTML elements
            //    $("#txtNo").html(No);
            //    $("#txtDOBaptism").html(DOBaptismStr);
            //    $("#txtDOB").html(DOBStr);
            //    $("#txtAge").html(Age);
            //    $("#txtPlaceOfBirth").html(PlaceOfBirth);
            //    $("#txtName").html(nameWithColon);
            //    $("#txtSurname").html(Surname);
            //    $("#txtSex").html(Sex);
            //    $("#txtFatherName").html(FatherName);
            //    $("#txtFatherSurName").html(FatherSurName);
            //    $("#txtMotherName").html(MotherName);
            //    $("#txtMotherSurName").html(MotherSurName);
            //    $("#txtNationality").html(Nationality);
            //    $("#txtDomicile").html(Domicile);
            //    $("#txtOccupation").html(FOccupation);
            //    $("#txtGodFather").html(GodFather);
            //    $("#txtGodMother").html(GodMother);
            //    $("#txtPlaceofBaptism").html(PlaceofBaptism);
            //    $("#txtMinister").html(Minister);
            //    $("#txtRemark").html(Remark1);
            //    $("#txtMotherTongue").html(BaptismCountry);
            //    $("#txtConformation").html(Conformation);
            //    $("#txtConformationpls").html(ConformationPls);
            //    $("#txtSpouse").html(Spouse);
            //    $("#txtMOD").html(MOD);
            //    $("#txtPlaceMarriage").html(PlaceofMarriage);
            //}
        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert(thrownError);
        }
    });
}
