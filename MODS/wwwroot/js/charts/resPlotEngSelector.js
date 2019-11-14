function generateEngSelector(engineOptions, engineCount) {
    var engSelEl = document.getElementById("engSelect");
    $(engSelEl).empty();
    var ddString;
    ddstring = "<select class='formInput thirdWide filterInput' id='residencyPlot_engine_dd'>";
    var funcs = [];
    for (var _i = 0; _i < engineCount; _i++) {
        (function (i) {
            funcs[i] = function () {
                if (i == 0) {
                    i = '';
                    var BtnText = 'Plot All';
                }
                else {
                    var BtnText = "Plot Eng " + engineOptions[i];
                };                
                ddstring = ddstring + "<option>" + BtnText + "</option>";
            }
        })(_i);
    };
    for (var j = 0; j < engineCount; j++) {
        if (engineCount > 0) {
            funcs[j]();
        }
    };
    ddstring = ddstring + "</select>";
    $(engSelEl).append(ddstring);
}