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
        url: 'GetBaptismCertificateRecordsByChurch',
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
        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert(thrownError);
        }
    });
}
