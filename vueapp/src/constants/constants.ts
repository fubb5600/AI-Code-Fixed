export const RULES = {
    required: [(value: any) => !!value || "此欄位必填"],
    required2: [(value: any) => value.length <= 30 || 'Max 30 characters']
    };