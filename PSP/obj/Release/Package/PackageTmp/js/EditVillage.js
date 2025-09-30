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
    $("#ddChruchName").val()
    switch (chruchName) {
        case "1":
            $("#ddChruchName").val("ST.DOMINIC SAVIO");
            break;
        case "2":
            $("#ddChruchName").val("Chruch2");
            break;
        case "3":
            $("#ddChruchName").val("Chruch3");
            break;
        case "4":
            $("#ddChruchName").val("Chruch4");
            break;
        case "5":
            $("#ddChruchName").val("Chruch5");
            break;
    
    }

});

function GetVillageDetails(chruchName, d)
{
    $.ajax({
        type: 'POST',
        url: 'GetVillageDetailsByID',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message != null ) {
                    
                $("#ddChruchName").val(result.message.ChruchName);
                $("#ddVillageName").val(result.message.VillageName);
                $("#txtMName").val(result.message.MotherName);
                $("#txtIDNo").val(result.message.Idno);

                if ($.trim(result.message.CatGroup) == "Catholic")
                {
                    $("#rdCat").attr('checked', 'checked');
                }
                else
                {
                    $("#rdNonCath").attr('checked', 'checked');
                }
                if ($.trim(result.message.Sex) == "Male") {
                    $("#rdMale").attr('checked', 'checked');
                }
                else {
                    $("#rdFemale").attr('checked', 'checked');
                }
                  //  $("#txtName").val(result.message.Name);
                $("#txtNoMaleChild").val(result.message.NoofMaleChildren);
                $("#txtHOF").val(result.message.Headoffamilyname);
                $("#txtNoFemaleChild").val(result.message.NoofFemaleChildren);
                $("#txtFname").val(result.message.FatherName);
                $("#txtOtherMember").val(result.message.OtherMembers);
                           

            }



        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

function OnUpdateVillage()
{
    var ChruchName = $("#ddChruchName").val();
    var VillageName = $("#ddVillageName").val();
    var MotherName = $("#txtMName").val();
    var Idno = $("#txtIDNo").val();
    var Sex = $('input[name=optradioSex]:checked').parent().text();
    var CatGroup = $('input[name=optradio]:checked').parent().text();;
    var NoofMaleChildren = $("#txtNoMaleChild").val();
    var Headoffamilyname = $("#txtHOF").val();
    var NoofFemaleChildren = $("#txtNoFemaleChild").val();
    var FatherName = $("#txtFname").val();
    var OtherMembers = $("#txtOtherMember").val();


    var baptismViewModelObj = {
        Id:parseInt(getParameterByName("Id")),
        ChruchName: ChruchName,
        VillageName: VillageName,
        MotherName: MotherName,
        Idno: Idno,
        Sex: Sex,
        CatGroup: CatGroup,
        NoofMaleChildren: NoofMaleChildren,
        Headoffamilyname: Headoffamilyname,
        NoofFemaleChildren: NoofFemaleChildren,
        FatherName: FatherName,
        OtherMembers: OtherMembers
    };



    $.ajax({
        type: 'POST',
        url: 'UpdateVillage',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: "{villageInfo:" + JSON.stringify(baptismViewModelObj) + "}",
        cache: false,
        success: function (result) {
            // debugger;
            alert(result.message);
            var baseUrl = "AddVillage";
            // Now append your query string variables to baseUrl
            // Ex : baseUrl=baseUrl+"?searchString=testing"; 
            window.location.href = baseUrl;
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });

}