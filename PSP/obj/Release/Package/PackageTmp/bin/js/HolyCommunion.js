//document.getElementById('btnSubmit').addEventListener('click', function () {
//    var isValid = true;
//    var requiredFields = document.querySelectorAll('.form-control[required]');

//    requiredFields.forEach(function (field) {
//        if (field.value.trim() === '') {
//            isValid = false;
//            field.classList.add('is-invalid');
//        } else {
//            field.classList.remove('is-invalid');
//        }
//    });

//    if (isValid) {
//        submitForm();
//    } else {
//        alert('Please fill out all required fields.');
//    }
//});

function submitForm() {
    debugger
    var formData = {
        ChurchName: $('#ddChruchName').val(),
        registrationNumber: $('#txtRegistrationNumber').val(),
        place: $('#txtPlaceHoly').val(),
        dateOfFHC: $('#txtDateofFHC').val(),
        minister: $('#txtMinisterFHC').val(),
        parish: $('#txtParishFHC').val(),
        church: $('#txtChurchFHC').val(),
        firstName: $('#txtFName').val(),
        lastName: $('#txtLName').val(),
        dob: $('#DOB').val(),
        gender: $('input[name="gender"]:checked').val(),
        age: $('#txtAge').val(),
        parishBaptism: $('#txtParishBaptism').val(),
        placeOfBirth: $('#txtPlaceBirth').val(),
        placeOfBaptism: $('#txtPlaceBaptism').val(),
        dateOfBaptism: $('#txtDateBaptism').val(),
        father: $('#txtFather').val(),
        mother: $('#txtMother').val(),
        notes: $('#txtNotes').val(),
        //FHCReport: getFHCReportData()
        FHCReport: $('#familyTable tbody').find('tr').map(function () {
            var issueDate = $(this).find('td:eq(0) input').val();
            var remark = $(this).find('td:eq(1) textarea').val();

            return {
                IssueDate: issueDate,
                Remark: remark
            };
        }).get()
    };
    console.log(formData);
    $.ajax({
        url: 'SaveHolyCommunion',
        type: 'POST',
        data: formData,
        success: function (response) {
            alert(response.message);
            location.reload();
        },
        error: function (xhr, status, error) {
            alert('An error occurred: ' + error);
        }
    });
}

function OnAddNewHolyCommunion() {
    debugger;
    var ChruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    var DateoffirstCommunion = "";
    if ($("#txtDateFC").val() != "") {
        DateoffirstCommunion = new Date($("#txtDateFC").val());
    }
    else {
        DateoffirstCommunion = "";
    }
    var SurName = $("#txtSurName").val();
    var PlaceoffirstCommunion = $("#txtPlaceFC").val();
    var NameSurnameoffather = $("#txtFatherName").val();
    var NameSurnamofMother = $("#txtMotherName").val();
    var Residence = $("#txtResidence").val();
    var Minister = $("#txtMinister").val();
    var Remark = $("#txtRemark").val();
    var No = $("#txtNo").val();
    

    var holyCommunionmViewModelObj = {
        ChruchName: ChruchName,
        Name: Name,
        DateoffirstCommunion: DateoffirstCommunion,
        SurName: SurName,
        PlaceoffirstCommunion: PlaceoffirstCommunion,
        NameSurnameoffather: NameSurnameoffather,
        NameSurnamofMother: NameSurnamofMother,
        Residence: Residence,
        Minister: Minister,
        Remark: Remark,
        No: No
    };



    $.ajax({
        type: 'POST',
        url: 'SaveHolyCommunion',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{holyCommunionmViewModel:" + JSON.stringify(holyCommunionmViewModelObj) + "}",
        cache: false,
        success: function (result) {
            alert(result.message);
            var baseUrl = "AddHolyCommunion";          
            window.location.href = baseUrl;
        },
        error: function (xhr, ajaxOptions, thrownError) {
            alert(thrownError);
        }
    });
}
function decodeSymbols(input) {
    return decodeURIComponent(input);
}

function PayCertificateBill(Registerno, Id) {
    var Registernos = decodeSymbols(Registerno)
    console.log(Id)
    $("#FamilyId").val(Id);

    $('#StringIdForOtherTypeBil').val(Registernos);
    var churchName = $("#ddChurchName").val();
    $('#ChurchName1').val(churchName);
    //window.location.href = "ViewCertificates?RegBaptismNo=" + regBaptismNo + "&C=" + churchName;

}
function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}

function OnSearchHolyByName()
{
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    if (chruchName != "") {

        $.ajax({
            type: 'POST',
            url: 'GetHolyDetailsByName',    
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: Name }),
            cache: false,
            success: function (result) {
                
                $("#tbtbody").empty();
                var index = 1;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {
                    
                   
                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnFullViewCertBaptismItem(this)'>" + result.message[i].Name + "<a></td>" +
                                      "<td>" + result.message[i].DateoffirstCommunion + "</td>" +
                                      "<td>" + result.message[i].PlaceoffirstCommunion + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnViewCertBaptismItem(this)'>View Certificate</a></td>" +
                                      "<td><a href='javascript:;' onclick='OnEditBaptismItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
                                      "</tr>";
                            tbodyHTML = tbodyHTML + tblHTML;
                            index++;
                                 
                        }
                     
                    $("#tbtbody").html(tbodyHTML);
                    GetTablePagging();
                    }

                               

            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });
    }
    else
    {
        alert("Please select atleast one Collage Name");
    }

}

function OnSearchChurchByName()
{
    var chruchName = $("#ddChruchName").val();
    var Name = $("#txtName").val();
    if (chruchName != "") {
        $.ajax({
            type: 'POST',
            url: 'GetChruchDetailsByName',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, Name: Name }),
            cache: false,
            success: function (result) {

                $("#tbtbody").empty();
                var index = 0;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {


                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                      "<td>" + result.message[i].Name + "</td>" +
                                      "<td>" + result.message[i].DateOfBirth + "</td>" +
                                      "<td>" + result.message[i].DateOfBaptism + "</td>" +
                                      "<td>" + result.message[i].Sex + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnViewCertBaptismItem(this)'>View Certificate</a></td>" +
                                     "<td><a href='javascript:;' onclick='OnEditBaptismItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
                                      "</tr>";
                        tbodyHTML = tbodyHTML + tblHTML;
                        index++;

                    }

                    $("#tbtbody").html(tbodyHTML);
                    GetTablePagging();
                }



            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });
    }
    else {
        alert("Please select atleast one Collage Name");
    }
}

function OnEditBaptismItem(ctr) {
    debugger;
    console.log("Reg No:", regBaptismNo);
    console.log("Church Name:", churchName);
    window.location.href = "EditHolyCommunion?RegHolytismNo=" + regBaptismNo + "&C=" + churchName;
}

function OnEditBaptismItem(ctr)
{
    debugger
    var regBaptismNo = $(ctr).data('reg-baptism-no'); 
    window.location.href = "EditHolyCommunion?Id=" + regBaptismNo + "&C=" + $("#ddChurchName").val(); 
}

function OnViewCertBaptismItem(ctr) {
    var regBaptismNo = $(ctr).data('reg-baptism-no');
    var churchName = $("#ddChurchName").val();
    window.location.href = "ViewCertificates?RegHolytismNo=" + regBaptismNo + "&ChurchName=" + churchName;
}
function OnViewPreCertBaptismItem(ctr) {
    var regBaptismNo = $(ctr).data('reg-baptism-no');
    var churchName = $("#ddChurchName").val();
    window.location.href = "ViewPreCertificates?RegHolytismNo=" + regBaptismNo + "&ChurchName=" + churchName;
}

function OnFullViewCertBaptismItem(ctr) {

    var NestId = ctr.parentElement.parentElement.firstElementChild.innerText;
    window.location.href = "FullViewHoly?Id=" + NestId + "&C=" + $("#ddChruchName").val();


}

function OnDeleteChurchById(id) {
    debugger;
    var chruchName = $("#ddChruchName").val();
    var Id = id;

    if (confirm("Are you sure you want to delete this?")) {

        $.ajax({
            type: 'POST',
            url: 'DeleteHolyByID',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, id: Id }),
            cache: false,
            success: function (result) {

                $("#tbtbody").empty();
                var index = 1;
                var tbodyHTML = "";
                if (result != null && result.message != null && result.message.length > 0) {


                    for (i = 0; i < result.message.length; ++i) {
                        var tblHTML = "<tr>" +
                                      "<td style='display:none'>" + result.message[i].ID + "</td>" +
                                      "<td>" + index + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnFullViewCertBaptismItem(this)'>" + result.message[i].Name + "<a></td>" +
                                      "<td>" + result.message[i].DateoffirstCommunion + "</td>" +
                                      "<td>" + result.message[i].PlaceoffirstCommunion + "</td>" +
                                      "<td><a href='javascript:;' onclick='OnViewCertBaptismItem(this)'>View Certificate</a></td>" +
                                      "<td><a href='javascript:;' onclick='OnEditBaptismItem(this)'><i class='fa fa-edit'> </i></a> / <a href='javascript:;' onclick=OnDeleteChurchById(" + result.message[i].ID + ")><i class='fa fa-trash'> </i></a></td>" +
                                      "</tr>";
                        tbodyHTML = tbodyHTML + tblHTML;
                        index++;

                    }

                    $("#tbtbody").html(tbodyHTML);
                    GetTablePagging();
                }




            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });

    }
    else {
        return false;
    }
}

function OnDeleteHolyItem(id) {
    debugger;
    var chruchName = $("#ddChurchName").val();
    var RegistrationNumber = id;

    if (confirm("Are you sure you want to delete this?")) {

        $.ajax({
            type: 'POST',
            url: 'DeleteHolyByID',
            dataType: 'json',
            cache: false,
            contentType: 'application/json; charset=utf­8',
            data: JSON.stringify({ chruchName: chruchName, RegistrationNumber: RegistrationNumber }),
            cache: false,
            success: function (result) {
                location.reload();    
            },
            error: function (xhr, ajaxOptions, thrownError) {
                // debugger;
                alert(thrownError);
            }
        });

    }
    else {
        return false;
    }
}