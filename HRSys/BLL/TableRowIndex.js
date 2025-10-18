
function Covert() {
    var MyRows = $('table#table1').find('tbody').find('tr');
    var MyIndexValue = "";
    var fruits = [];
    
    for (var i = 0; i < MyRows.length; i++) {
        MyIndexValue = $(MyRows[i + 1]).find('td:eq(0)').html();
        
        fruits.push(  MyIndexValue);

     
    }

    
   // alert(dataV);

   var Data = JSON.stringify(fruits);
    var Url = "/Applications/LevelIndex/";
   // $.getJSON(Url, Data);
    $.ajax({
        url: Url,
        type: "GET",
        data: {values: fruits.toString()},
        cache: false,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {

        }
    });

    //$('#table .LevelNameCell').each(function () {
    //    alert($(this).html());
    //});
   // var t = document.querySelector("table");
    //var t = document.getElementById("table1");
    //var j = [].reduce.call(t.rows, function (res, row) {
    //    res[row.cells[0].textContent.slice(0, -1)] = row.cells[0].textContent;
    //    return res
    //}, {});
   // var table = $('#table').tableToJSON();
    //var DataJ = JSON.stringify(j, null, 2);
    //alert(table);
 
    //var rows = [];
    //var table = $('#table').DataTable();

    //table.rows().eq(0).each(function (index) {
    //    var row = table.row(index);

    //    var data = row.data();
    //    // ... do something with data(), or row.node(), etc
    //});
    //$('#table > tbody  > tr').each(function (i, n) {
    //            var $row = $(n);
    //            rows.push({
    //                display_name: $row.find('td:eq(0)').text(),
                 
    //            });
    //        });
    //       var dataV= JSON.stringify(rows);
    //       alert(dataV);
    //    $(function () {
    //       // console.log(convertTableToJson());
    //    });
    
}
