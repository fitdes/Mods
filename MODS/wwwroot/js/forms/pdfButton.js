function pdfButton(document, window, index) {
    var input = document.getElementsByClassName("inputFile")[0];
    var label = input.nextElementSibling,
        labelVal = label.innerHTML;
    var fileNameTitleBox = document.getElementsByClassName("inputFileIntroDiv")[0];
    var fileNameBox = document.getElementsByClassName("inputFileDiv")[0];
    input.addEventListener('change', function (e) {
        var fileName = e.target.value.split('\\').pop();
        if (fileName) {
            label.querySelector('span').innerHTML = "Change File";
            fileNameBox.innerHTML = fileName;
            $(fileNameTitleBox).show();
            $(fileNameBox).show();
        }
        else {
            label.innerHTML = labelVal;
        }
    });
}

/*
	By Osvaldas Valutis, www.osvaldas.info
	Available for use under the MIT License
*/