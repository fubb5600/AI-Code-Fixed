import {
    HomeIcon, StretchingIcon, RubberStampIcon,  SettingsIcon, ClipboardTextIcon,
    MoneybagIcon, MapPinFilledIcon 
} from 'vue-tabler-icons';


const sidebarItem = [
    {
        header: "首頁",
        icon: HomeIcon,
        to: "/main/dashboard",
    },
    {
        header: '基本資料管理',
        icon: ClipboardTextIcon,
        subItems:
            [
                {
                    title: "組織架構",
                    to: "/main/CompanyOrganization",
                },
                {
                    title: "員工帳號",
                    to: "/main/UserInfo",
                }
            ]
    },
    {
        header: '考勤資料管理',
        icon: MapPinFilledIcon,
        subItems:
            [
                {
                    title: "打卡紀錄",
                    to: "/main/SignIn",
                },
                {
                    title: "請假紀錄",
                    to: "/main/TakeLeave",
                },
                {
                    title: "員工特休查詢",
                    to: "/main/AnnualLeave",
                }
            ]
    },
    {
        header: '外勤登錄管理',
        icon: StretchingIcon,
        subItems:
            [
                {
                    title: "外勤紀錄",
                    to: "/main/FieldWork",
                },
            ]
    },
    {
        header: '用印申請管理',
        icon: RubberStampIcon,
        subItems: [
            {
                title: "用印紀錄",
                to: "/main/StampApply",
            }
        ],
    },
    {
        header: '費用請款管理',
        icon: MoneybagIcon,
        subItems:
            [
                {
                    title: "差旅費申請",
                    to: "/main/TravelExpenseApply",
                },
                {
                    title: "一般請款申請",
                    to: "/main/InvoiceApply",
                }
            ]
    },
    {
        header: '系統後台管理',
        icon: SettingsIcon,
        subItems:
            [  
                {
                    title: "考勤設定",
                    to: "/main/AttendanceSetting",
                },
                {
                    title: "權限設定",
                    to: "/main/PermissionSetting",
                },
                {
                    title: "行事曆設定",
                    to: "/main/EventCalendar",
                },
                {
                    title: "合作單位維護",
                    to: "/main/CooperationUnit",
                },
                {
                    title: "公文發布維護",
                    to: "/main/AnnouncePublish",
                }
            ]
    }
];

export default sidebarItem;

