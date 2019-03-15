function pdfButton (document, window, index) {
	var input = document.getElementsByClassName("inputFile")[0];
	var label = input.nextElementSibling,
		labelVal = label.innerHTML;
	input.addEventListener('change', function (e) {
		var fileName = e.target.value.split('\\').pop();

		if (fileName)
			label.querySelector('span').innerHTML = fileName;
		else
			label.innerHTML = labelVal;
	});
}

/*
	By Osvaldas Valutis, www.osvaldas.info
	Available for use under the MIT License
*/