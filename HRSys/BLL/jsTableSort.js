$(document).ready(function () {
    $("tbody.connectedSortable").sortable({
        connectWith: ".connectedSortable",
        helper: "clone",
        cursor: "move",
        zIndex: 99999,
        receive: function (event, ui) {
            /* here you can access the dragged row via ui.item
               ui.item has been removed from the other table, and added to "this" table
            */
            var addedTo = $(this).closest("table.mytable"),
              removedFrom = $("table.mytable").not(addedTo);
            $('#mytable .id').each(function () {
                alert($(this).html());
            });
            alert("The ajax should be called for adding to " + addedTo.attr("id") + " and removing from " + removedFrom.attr("id"));
        }
    });
});