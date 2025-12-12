<template>
    <v-row>
        <v-col cols="4" class="me-auto">
            <v-text-field v-model="keywords"
                          label="關鍵字查詢"
                          variant="outlined"
                          density="compact"
                          single-line
                          color="secondary"
                          clearable>
                <template v-slot:prepend-inner>
                    <v-tooltip location="bottom">
                        <template v-slot:activator="{ props }">
                            <v-icon v-bind="props"
                                    icon="mdi-magnify" @click="searchItem" :loading="loading"></v-icon>
                        </template>
                        查詢
                    </v-tooltip>
                    <v-divider class="ms-3" inset vertical></v-divider>
                </template>
            </v-text-field>
        </v-col>


        <v-col cols="auto" v-if="selected.length == 0">
            <v-btn v-permission="[8]" prepend-icon="mdi-export-variant" color="secondary" @click="">
                匯出
            </v-btn>
        </v-col>
        <v-col cols="auto" v-if="selected.length == 0">
            <v-btn v-permission="[5]" prepend-icon="mdi-plus" color="secondary" @click="addPersonalInfo">
                新增
            </v-btn>
        </v-col>
        <v-col cols="auto" v-else>
            <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
            <v-btn v-permission="[7]" prepend-icon="mdi-delete-sweep" color="error" @click="deleteMultiPersonalInfo(selected)">
                刪除
            </v-btn>
        </v-col>
    </v-row>

    <v-card class="custom-outlined-card mt-5" variant="outlined">
        <v-data-table 
                      :headers="headers"
                      :items="personalInfoData"
                      item-value="Id"
                      :sort-by="[{ key: 'EditDate', order: 'desc' }]"
                      return-object>
            <template v-slot:item.UserInfo.Status="{ value }">
                <v-chip :color="getColor(value)" label> {{ displayNameForTableType(value.toString()) }} </v-chip>
            </template>
            <template v-slot:item.Action="{ item }">
                <v-icon v-permission="[6]" color="primary" @click="editPersonalInfo(item)">mdi-lead-pencil </v-icon>
                <v-icon v-permission="[7]" color="primary" @click="deletePersonalInfo(item.Id)" v-show="false">mdi-delete</v-icon>
            </template>
        </v-data-table>
    </v-card>
    <PersonalInfoEditDialog v-model="personalInfoEditDialog.visible" @result="personalInfoEditDialogResult" :add="personalInfoEditDialog.add" :edit="personalInfoEditDialog.edit" />
    <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
</template>


<script setup lang="ts">
    import { ref, watch } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type PersonalInfoEditDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';
    import { type PersonalInfo, type PersonalInfoViewModel, type PersonalInfoQueryViewModel, type DeleteViewModel } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { displayNameForTableType } from '@/utils/conversionUtils';
    import { useStore } from 'vuex';

    import BaseCard from '@/components/BaseCard.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue'
    import MessageDialog from '@/components/MessageDialog.vue';
    import PersonalInfoEditDialog from '@/components/main/basic/PersonalInfoEditDialog.vue';


    const props = defineProps({
        data: {
            type: Object as () => PersonalInfo[] | null,
            default: null,
        }
    });

    const emit = defineEmits<{
        'result': [val: Boolean],
        'close': [val: Boolean]
    }>();

    const stroe = useStore();
    const selected = ref([]);
    const loading = ref(false);
    const keywords = ref('');
    const actionMode = ref('');
    const personalInfoData = ref<PersonalInfo[] | null>([]);
    const defaultData = ref<PersonalInfoViewModel>({
        Id: 0,
        Gender: '',
        BloodType: '',
        Birth: '',
        MaritalStatus: '',
        IDNo: '',
        MobilePhone: '',
        ResidenceAddr: '',
        Address: '',
        EmergencyContact: '',
        Relationships: '',
        HomePhone: '',
        CellPhone: '',
        CollegeGraduated: '',
        Department: '',
        Degree: '',
        GraduationOrNot: '',
        EnrollmentDate: '',
        WithdrawalDate: '',
        Memo: '',
        FileName: '',
        UploadDate: '',
        Path: '',
        UserInfoId: 0
    });
    const headers = ref([
        { title: '姓名', key: 'UserInfo.UserName', align: 'start', sortable: false },
        { title: '英文名字', key: 'UserInfo.EnglishName', align: 'start', sortable: false },
        { title: '狀態', key: 'UserInfo.Status' },
        { title: '帳號', key: 'UserInfo.Account', sortable: false },
        { title: '權限', key: 'UserInfo.Group.GroupName' },
        { title: '動作', key: 'Action', sortable: false, align: 'center' }
    ]);
    const personalInfoEditDialog = ref<PersonalInfoEditDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });


    watch(() => props.data, (newVal) => {
        if (newVal) {
            personalInfoData.value = newVal;
        }
    });


    const searchItem = async () => {
        const url = '/api/Main/PersonalInfo';
        const param: PersonalInfoQueryViewModel =
        {
            Role: 0,
            KeyWords: keywords.value,
        };

        loading.value = true;

        try {
            const response: ApiResponse<PersonalInfo[]> = await get<PersonalInfo[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                personalInfoData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(response.Message);
        }

        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/PersonalInfo';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog('刪除成功！');
                await searchItem();
            }
            else {
                openErrorDialog(response.Message);
            }
        }
        catch (error: any) {
            openErrorDialog(error.Message);
        }
    };

    const addPersonalInfo = () => {
        actionMode.value = '新增';
        personalInfoEditDialog.value.add = Object.assign({}, defaultData.value);
        personalInfoEditDialog.value.visible = true;
    };

    const editPersonalInfo = (info: PersonalInfo) => {
        actionMode.value = '更新';
        personalInfoEditDialog.value.edit =JSON.parse(JSON.stringify(info))
        personalInfoEditDialog.value.visible = true;
    };

    const deletePersonalInfo = (Id: number) => {

    };

    const deleteMultiPersonalInfo = (selected: PersonalInfo[]) => {
        if (selected.length > 0) {

        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const personalInfoEditDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            confirmResult(true);
            await searchItem();
        }
        else {
            confirmResult(false);
        }
    };

    const getColor = (status: boolean) => {
        if (status) return 'green'
        else return 'red'
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
    };

    const openSuccessDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '成功';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-check-circle-outline',
            color: 'success',
        };
    }

    const openErrorDialog = (message: string) => {
        messageDialog.value.visible = true;
        messageDialog.value.title = '失敗';
        messageDialog.value.message = `${message}`;
        messageDialog.value.iconConfig = {
            material: 'mdi-alert-circle-outline',
            color: 'error',
        };
    }
</script>
