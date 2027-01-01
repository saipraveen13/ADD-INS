
using System;
using System.Collections.Generic;

using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;

namespace MyNameAddin
{
    [Transaction(TransactionMode.ReadOnly)]
    public class GetElementIds : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            try
            {
                // Step 1: Get the active Revit document
                UIDocument uidoc =
                    commandData.Application.ActiveUIDocument;

                // Step 2: Get selected element IDs
                ICollection<ElementId> selectedIds =
                    uidoc.Selection.GetElementIds();

                // Step 3: Create an empty list
                List<string> res = new List<string>();

                // Step 4: Check whether elements are selected
                if (selectedIds.Count == 0)
                {
                    TaskDialog.Show(
                        "Element IDs",
                        "Please select at least one element."
                    );

                    return Result.Cancelled;
                }

                // Step 5: Loop through selected element IDs
                foreach (ElementId id in selectedIds)
                {
                    res.Add(id.ToString());
                }

                // Step 6: Display the extracted IDs
                TaskDialog.Show(
                    "Element IDs",
                    string.Join(Environment.NewLine, res)
                );

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
