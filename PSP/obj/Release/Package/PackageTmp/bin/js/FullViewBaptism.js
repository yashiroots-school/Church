function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}
$(function () {
    $(".datepicker").datepicker();
    //$('#tblStudent').DataTable();
    var d = getParameterByName("Id");
    var chruchName = getParameterByName("C");
    GetBaptismData(chruchName, d);  

});

function GetBaptismData(chruchName,d)
{
    $.ajax({
        type: 'POST',
        url: 'GetBaptismDetails',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {
                    
                    $("#txtNo").html(result.message.No);
                    $("#txtDOBaptism").html(result.message.DOBaptismStr);
                    $("#txtDOB").html(result.message.DOBStr);
                    $("#txtAge").html(result.message.Age);
                    $("#txtPlaceOfBirth").html(result.message.PlaceOfBirth);
                    $("#txtName").html(result.message.Name);
                    $("#txtSurname").html(result.message.Surname);
                    $("#txtSex").html(result.message.Sex);
                    $("#txtFatherName").html(result.message.FatherName);
                    $("#txtFatherSurName").html(result.message.FatherSurName);
                    $("#txtMotherName").html(result.message.MotherName);
                    $("#txtMotherSurName").html(result.message.MotherSurName);
                    $("#txtNationality").html(result.message.Nationality);
                    $("#txtDomicile").html(result.message.Domicile);
                    $("#txtOccupation").html(result.message.Occupation);
                    $("#txtGodFather").html(result.message.GodFather);
                    $("#txtGodMother").html(result.message.GodMother);
                    $("#txtPlaceofBaptism").html(result.message.PlaceofBaptism);
                    $("#txtMinister").html(result.message.Minister);
                    $("#txtRemark").html(result.message.Remark);        

            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}







