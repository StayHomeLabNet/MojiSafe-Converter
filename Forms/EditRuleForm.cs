using MojiSafe_Converter.Models;

namespace MojiSafe_Converter.Forms;

public partial class EditRuleForm : AddRuleForm
{
    public EditRuleForm(ReplacementRule rule) : base(rule, "RuleForm.EditTitle")
    {
    }
}
