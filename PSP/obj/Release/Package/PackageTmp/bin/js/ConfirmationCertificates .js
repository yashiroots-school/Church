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
    GetVillageDetails(chruchName, d);  

});
function Datechage(date)
{
    var parts = date.split('-'); // [2025, 09, 12]
    var formattedDate = parts[0] + '/' + parts[1] + '/' + parts[2]; // "12/09/2025"
    return formattedDate;

}
function GetVillageDetails(chruchName, d)
{
    $.ajax({
        type: 'POST',
        url: 'GetConfirmationDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {
                var consfirmation = Datechage(result.message.DateofConfirmationStr);
                var DOB = Datechage(result.message.DateofBaptismStr);
                console.log(consfirmation);
                $("#txtName").html(result.message.Name);
                $("#txtSurName").html(result.message.Surname);
                $("#txtFName").html(result.message.FatherName);
                $("#txtMName").html(result.message.MotherName);
                $("#txtDOB").html(DOB);
                $("#txtPOB").html(result.message.PlaceofBaptism);
                $("#txtResidence").html(result.message.Residence);
                $("#txtGodFather").html(result.message.GodFather);
                $("#txtGODMother").html(result.message.GodMother);
                $("#txtDOC").html(consfirmation);
                $("#txtPOC").html(result.message.PlaceofConfirmation);
                $("#txtMOC").html(result.message.MinisterofConfirmation);

            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}


