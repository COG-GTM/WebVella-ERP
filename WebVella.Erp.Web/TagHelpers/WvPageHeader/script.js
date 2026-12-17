//ErpEvent.DISPATCH('WebVella.Erp.Web.Components.PcForm',{htmlId:null,action:'submit',payload:null})

function WebVellaErpWebComponentsPcPageHeader_Init(elementId) {
    const elementHtmlId = '#wv-' + elementId;
    const fakeElementId = "wv-fake-" + elementId;
    const elementPosition = $(elementHtmlId).offset();
    const elementHeight = $(elementHtmlId).outerHeight();

    //$("#body-inner-wrapper-2").scroll(function () {
    //    if ($("#body-inner-wrapper-2").scrollTop() > elementPosition.top) {
    //        //Append fake element to preserve height
    //        if (!$(elementHtmlId).hasClass("fixed")) {
    //            $("<div/>").css("height", elementHeight).attr("id", fakeElementId).insertAfter(elementHtmlId);
    //            $(elementHtmlId).addClass('fixed');
    //        }
    //    } else {
    //        if ($(elementHtmlId).hasClass("fixed")) {
    //            $("#" + fakeElementId).remove();
    //            $(elementHtmlId).removeClass('fixed');
    //        }
    //    }
    //});    	
    $(window).scroll(function () {
        if ($(window).scrollTop() > elementPosition.top) {
            //Append fake element to preserve height
            if (!$(elementHtmlId).hasClass("fixed")) {
                $("<div/>").css("height", elementHeight).attr("id", fakeElementId).insertAfter(elementHtmlId);
                $(elementHtmlId).addClass('fixed');
            }
        } else {
            if ($(elementHtmlId).hasClass("fixed")) {
                $("#" + fakeElementId).remove();
                $(elementHtmlId).removeClass('fixed');
            }
        }
    });  
}

