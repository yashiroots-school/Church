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
    GetFamilyData(chruchName, d);   

});

function GetFamilyData(chruchName, d)
{
    $.ajax({
        type: 'POST',
        url: 'GetFamilyDetails',
        dataType: 'json',
        cache: false,
        contentType: 'application/json; charset=utf­8',
        data: JSON.stringify({ chruchName: chruchName, Id: d }),
        cache: false,
        success: function (result) {
            debugger;
            if (result != null && result.message.HOF != null) {
                $("#txtID").html(d);
                $("#txtSurname").html(result.message.HOF.Surname);
                $("#txtname").html(result.message.HOF.Name);
                $("#ddEthnicity").html(result.message.HOF.Ethnicity);
                $("#txtONo").html(result.message.HOF.OfficePhoneNo);
                $("#txtPNo").html(result.message.HOF.PersonalPhoneNo);
                $("#txtDNo").html(result.message.HOF.DoorNo);
                $("#txtStreet").html(result.message.HOF.StreetNo);
                $("#txtState").html(result.message.HOF.State);
                $("#txtZone").html(result.message.HOF.Zone);
                $("#txtOMail").html(result.message.HOF.OfficeEmail);
                $("#txtPMail").html(result.message.HOF.PersonalEmail);
                $("#ddExtPerson").html(result.message.HOF.ExtraordinaryPersons);
                $("#ddResidence").html(result.message.HOF.Residence);
                $("#txtYOJ").html(result.message.HOF.YearofjoiningOLSHParishStr);
                $("#ddStatus").html(result.message.HOF.Status);
                $("#txtOD").html(result.message.HOF.OtherDetails);
            }

            if (result != null && result.message.FD != null && result.message.FD.length > 0) {

                for (i = 0; i < result.message.FD.length; i++) {
                   
                    if(result.message.FD[i].FamilyMemberType == "1")
                    {
                        $("#cerNo").text(result.message.FD[i].CertificatesNo);
                        $("#ddChruchName").html(result.message.FD[i].ChruchName);
                        $("#txtNameF").html(result.message.FD[i].Name);
                        $("#txtDOBF").html(result.message.FD[i].DateofBirthStr);
                        $("#ddPOBCF").html(result.message.FD[i].Country);
                        $("#txtPOBF").html(result.message.FD[i].Place);
                        $("#txtDOBaF").html(result.message.FD[i].DateofBaptismStr);
                        $("#txtPOBCNF").html(result.message.FD[i].PBChruchName);
                        $("#txtPOBCPF").html(result.message.FD[i].PBChruchPlace);
                        $("#txtSexF").html(result.message.FD[i].Sex);
                        $("#txtGodFatherF").html(result.message.FD[i].GodFather);
                        $("#txtGodMotherF").html(result.message.FD[i].GodMother);
                        $("#txtDOCF").html(result.message.FD[i].DateofConfirmationStr);
                        $("#txtPOCCNF").html(result.message.FD[i].PCChruchName);
                        $("#txtPOCCPF").html(result.message.FD[i].PCChruchPlace);
                        $("#txtPOCPNF").html(result.message.FD[i].PCChruchPristName);
                        $("#txtDOFCF").html(result.message.FD[i].DateoffirstcommunionStr);
                        $("#txtNOSF").html(result.message.FD[i].Nameoftheschools);
                       $("#txtPCCNF").html(result.message.FD[i].PCOChruchName);
                       $("#txtPCCPF").html(result.message.FD[i].PCOChruchPlace);
                       $("#txtPOSF").html(result.message.FD[i].Placeoftheschools);
                       $("#txtQualificationF").html(result.message.FD[i].Qualification);
                       $("#ddOccupationF").html(result.message.FD[i].Occupation);
                       $("#txtDOMF").html(result.message.FD[i].DateofMarriageStr);
                       $("#txtPOMCNF").html(result.message.FD[i].PMChruchName);
                       $("#txtPOMCPF").html(result.message.FD[i].PMChruchPlace);
                       $("#ddMassPreF").html(result.message.FD[i].MassPreferance);
                       $("#ddChruchActF").html(result.message.FD[i].ChurchActivities);
                       $("#txtDOAF").html(result.message.FD[i].DateofAnointmentStr);
                       $("#txtPOAF").html(result.message.FD[i].PlaceofAnointment);
                       $("#txtDODF").html(result.message.FD[i].DateofDeathStr);
                       $("#txtCementaryF").html(result.message.FD[i].Cemetary);
                       $("#txtODF").html(result.message.FD[i].OtherDetails);

                    }
                    if (result.message.FD[i].FamilyMemberType == "2") {
                        $("#cerNo").text(result.message.FD[i].CertificatesNo);
                        $("#ddChruchName").html(result.message.FD[i].ChruchName);
                        $("#txtNameM").html(result.message.FD[i].Name);
                        $("#txtDOBM").html(result.message.FD[i].DateofBirthStr);
                        $("#ddPOBCM").html(result.message.FD[i].Country);
                        $("#txtPOBM").html(result.message.FD[i].Place);
                        $("#txtDOBaM").html(result.message.FD[i].DateofBaptismStr);
                        $("#txtPOBCNM").html(result.message.FD[i].PBChruchName);
                        $("#txtPOBCPM").html(result.message.FD[i].PBChruchPlace);
                        $("#txtSexM").html(result.message.FD[i].Sex);
                        $("#txtGodFatherM").html(result.message.FD[i].GodFather);
                        $("#txtGodMotherM").html(result.message.FD[i].GodMother);
                        $("#txtDOCM").html(result.message.FD[i].DateofConfirmationStr);
                        $("#txtPOCCNM").html(result.message.FD[i].PCChruchName);
                        $("#txtPOCCPM").html(result.message.FD[i].PCChruchPlace);
                        $("#txtPOCPNM").html(result.message.FD[i].PCChruchPristName);
                        $("#txtDOFCM").html(result.message.FD[i].DateoffirstcommunionStr);
                        $("#txtNOSM").html(result.message.FD[i].Nameoftheschools);
                        $("#txtPCCNM").html(result.message.FD[i].PCOChruchName);
                        $("#txtPCCPM").html(result.message.FD[i].PCOChruchPlace);
                        $("#txtPOSM").html(result.message.FD[i].Placeoftheschools);
                        $("#txtQualificationM").html(result.message.FD[i].Qualification);
                        $("#ddOccupationM").html(result.message.FD[i].Occupation);
                        $("#txtDOMM").html(result.message.FD[i].DateofMarriageStr);
                        $("#txtPOMCNM").html(result.message.FD[i].PMChruchName);
                        $("#txtPOMCPM").html(result.message.FD[i].PMChruchPlace);
                        $("#ddMassPreM").html(result.message.FD[i].MassPreferance);
                        $("#ddChruchActM").html(result.message.FD[i].ChurchActivities);
                        $("#txtDOAM").html(result.message.FD[i].DateofAnointmentStr);
                        $("#txtPOAM").html(result.message.FD[i].PlaceofAnointment);
                        $("#txtDODM").html(result.message.FD[i].DateofDeathStr);
                        $("#txtCementaryM").html(result.message.FD[i].Cemetary);
                        $("#txtODM").html(result.message.FD[i].OtherDetails);

                    }
                    if (result.message.FD[i].FamilyMemberType == "3") {
                        $("#cerNo").text(result.message.FD[i].CertificatesNo);
                        $("#ddChruchName").html(result.message.FD[i].ChruchName);
                        $("#txtNameC").html(result.message.FD[i].Name);
                        $("#txtDOBC").html(result.message.FD[i].DateofBirthStr);
                        $("#ddPOBCC").html(result.message.FD[i].Country);
                        $("#txtPOBC").html(result.message.FD[i].Place);
                        $("#txtDOBaC").html(result.message.FD[i].DateofBaptismStr);
                        $("#txtPOBCNC").html(result.message.FD[i].PBChruchName);
                        $("#txtPOBCPC").html(result.message.FD[i].PBChruchPlace);
                        $("#txtSexC").html(result.message.FD[i].Sex);
                        $("#txtGodFatherC").html(result.message.FD[i].GodFather);
                        $("#txtGodMotherC").html(result.message.FD[i].GodMother);
                        $("#txtDOCC").html(result.message.FD[i].DateofConfirmationStr);
                        $("#txtPOCCNC").html(result.message.FD[i].PCChruchName);
                        $("#txtPOCCPC").html(result.message.FD[i].PCChruchPlace);
                        $("#txtPOCPNC").html(result.message.FD[i].PCChruchPristName);
                        $("#txtDOFCC").html(result.message.FD[i].DateoffirstcommunionStr);
                        $("#txtNOSC").html(result.message.FD[i].Nameoftheschools);
                        $("#txtPCCNC").html(result.message.FD[i].PCOChruchName);
                        $("#txtPCCPC").html(result.message.FD[i].PCOChruchPlace);
                        $("#txtPOSC").html(result.message.FD[i].Placeoftheschools);
                        $("#txtQualificationC").html(result.message.FD[i].Qualification);
                        $("#ddOccupationC").html(result.message.FD[i].Occupation);
                        $("#txtDOMC").html(result.message.FD[i].DateofMarriageStr);
                        $("#txtPOMCNC").html(result.message.FD[i].PMChruchName);
                        $("#txtPOMCPC").html(result.message.FD[i].PMChruchPlace);
                        $("#ddMassPreC").html(result.message.FD[i].MassPreferance);
                        $("#ddChruchActC").html(result.message.FD[i].ChurchActivities);
                        $("#txtDOAC").html(result.message.FD[i].DateofAnointmentStr);
                        $("#txtPOAC").html(result.message.FD[i].PlaceofAnointment);
                        $("#txtDODC").html(result.message.FD[i].DateofDeathStr);
                        $("#txtCementaryC").html(result.message.FD[i].Cemetary);
                        $("#txtODC").html(result.message.FD[i].OtherDetails);
                    }
                    if (result.message.FD[i].FamilyMemberType == "4") {
                        $("#cerNo").text(result.message.FD[i].CertificatesNo);
                        $("#ddChruchName").html(result.message.FD[i].ChruchName);
                        $("#txtNameR").html(result.message.FD[i].Name);
                        $("#txtDOBR").html(result.message.FD[i].DateofBirthStr);
                        $("#ddPOBCR").html(result.message.FD[i].Country);
                        $("#txtPOBR").html(result.message.FD[i].Place);
                        $("#txtDOBaR").html(result.message.FD[i].DateofBaptismStr);
                        $("#txtPOBCNR").html(result.message.FD[i].PBChruchName);
                        $("#txtPOBCPR").html(result.message.FD[i].PBChruchPlace);
                        $("#txtSexR").html(result.message.FD[i].Sex);
                        $("#txtGodFatherR").html(result.message.FD[i].GodFather);
                        $("#txtGodMotherR").html(result.message.FD[i].GodMother);
                        $("#txtDOCR").html(result.message.FD[i].DateofConfirmationStr);
                        $("#txtPOCCNR").html(result.message.FD[i].PCChruchName);
                        $("#txtPOCCPR").html(result.message.FD[i].PCChruchPlace);
                        $("#txtPOCPNR").html(result.message.FD[i].PCChruchPristName);
                        $("#txtDOFCR").html(result.message.FD[i].DateoffirstcommunionStr);
                        $("#txtNOSR").html(result.message.FD[i].Nameoftheschools);
                        $("#txtPCCNR").html(result.message.FD[i].PCOChruchName);
                        $("#txtPCCPR").html(result.message.FD[i].PCOChruchPlace);
                        $("#txtPOSR").html(result.message.FD[i].Placeoftheschools);
                        $("#txtQualificationR").html(result.message.FD[i].Qualification);
                        $("#ddOccupationR").html(result.message.FD[i].Occupation);
                        $("#txtDOMR").html(result.message.FD[i].DateofMarriageStr);
                        $("#txtPOMCNR").html(result.message.FD[i].PMChruchName);
                        $("#txtPOMCPR").html(result.message.FD[i].PMChruchPlace);
                        $("#ddMassPreR").html(result.message.FD[i].MassPreferance);
                        $("#ddChruchActR").html(result.message.FD[i].ChurchActivities);
                        $("#txtDOAR").html(result.message.FD[i].DateofAnointmentStr);
                        $("#txtPOAR").html(result.message.FD[i].PlaceofAnointment);
                        $("#txtDODR").html(result.message.FD[i].DateofDeathStr);
                        $("#txtCementaryR").html(result.message.FD[i].Cemetary);
                        $("#txtODR").html(result.message.FD[i].OtherDetails);
                    }
                }
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            // debugger;
            alert(thrownError);
        }
    });
}

