<template>
    <v-form ref="userInfoFormRef">
        <v-row>
            <v-col cols="6">
                <div class="font-weight-bold">姓名</div>
                <v-text-field v-model="userInfoForm.UserName"
                              :rules="readonly('UserName') ? [] :rules.required"
                              :readonly="TextBoxReadonly()"
                              :bg-color="TextBoxReadonly() ? 'grey-lighten-3' : ''"
                              :clearable="!TextBoxReadonly()"
                              placeholder="請填寫中文全名"
                              density="compact"
                              variant="outlined">
                </v-text-field>
            </v-col>
            <v-col cols="6">
                <div class="font-weight-bold">英文名字</div>
                <v-text-field v-model="userInfoForm.EnglishName"
                              :rules="readonly('EnglishName') ? [] :rules.required"
                              :clearable="!TextBoxReadonly()"
                              placeholder="請填寫英文名"
                              density="compact"
                              variant="outlined">
                </v-text-field>
            </v-col>
            <v-col cols="6">
                <div class="font-weight-bold">帳號</div>
                <v-text-field v-model="userInfoForm.Account"
                              :rules="readonly('Account') ? [] :rules.required"
                              :readonly="TextBoxReadonly()"
                              :bg-color="TextBoxReadonly() ? 'grey-lighten-3' : ''"
                              :clearable="!TextBoxReadonly()"
                              placeholder="請填寫Email"
                              density="compact"
                              variant="outlined">
                </v-text-field>
            </v-col>
            <v-col cols="6">
                <div class="font-weight-bold">密碼</div>
                <v-text-field v-model="userInfoForm.Password"
                              :rules="readonly('Password') ? [] :rules.required"
                              :append-inner-icon="visible ? 'mdi-eye-off' : 'mdi-eye'"
                              :type="visible ? 'text' : 'password'"
                              @click:append-inner="visible = !visible"
                              :clearable="!TextBoxReadonly()"
                              placeholder="請填寫密碼"
                              density="compact"
                              variant="outlined">
                </v-text-field>
            </v-col>
            <v-col cols="6">
                <div class="font-weight-bold">狀態</div>
                <v-select v-model="userInfoForm.Status"
                          :items="statusItems"
                          item-text="title"
                          item-value="value"
                          :readonly="readonly('Status')"
                          :bg-color="readonly('Status') ? 'grey-lighten-3' : ''"
                          density="compact"
                          variant="outlined">
                </v-select>
            </v-col>
            <v-col cols="6">
                <div class="font-weight-bold">群組</div>
                <v-select v-model="userInfoForm.GroupId"
                          :rules="readonly('GroupId') ? [] :rules.required"
                          :items="groupItems"
                          item-title="text"
                          item-value="value"
                          :readonly="readonly('GroupId')"
                          :bg-color="readonly('GroupId') ? 'grey-lighten-3' : ''"
                          density="compact"
                          variant="outlined"></v-select>
            </v-col>
            <v-col cols="6">
                <div class="font-weight-bold">到職日</div>
                <v-text-field v-model="userInfoForm.OnBoardDate"
                              :rules="readonly('OnBoardDate') ? [] :rules.required"
                              :readonly="readonly('OnBoardDate')"
                              :bg-color="readonly('OnBoardDate') ? 'grey-lighten-3' : ''"
                              :clearable="!readonly('OnBoardDate')"
                              density="compact"
                              variant="outlined"
                              type="date"></v-text-field>
            </v-col>
            <v-col cols="6">
                <div class="font-weight-bold">分公司</div>
                <v-select v-model="userInfoForm.CompanyId"
                          :rules="readonly('CompanyId') ? [] :rules.required"
                          :items="companyItems"
                          item-title="text"
                          item-value="value"
                          :readonly="readonly('CompanyId')"
                          :bg-color="readonly('CompanyId') ? 'grey-lighten-3' : ''"
                          density="compact"
                          variant="outlined"></v-select>
            </v-col>
        </v-row>
    </v-form>
    <div class="d-flex justify-center gap-2 mt-5">
        <v-btn color="secondary" variant="flat" size="large" :loading="loading" @click="save" v-show="props.isShowSave">儲存</v-btn>
        <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog" v-show="props.isShowClose">關閉</v-btn>
    </div>
</template>


<script setup lang="ts">
    import { ref, watch, onMounted, computed, watchEffect } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type UserInfo, type UserInfoViewModel, type Group } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { useStore } from 'vuex';
    

    const props = defineProps({
        data: {
            type: Object as () => UserInfo | null,
            default: null,
        },
        add: {
            type: Object as () => UserInfo | null,
            default: null,
        },
        edit: {
            type: Object as () => UserInfoViewModel | null,
            default: null,
        },
        isShowClose: {
            type: Boolean,
            default: false,  // 預設為不顯示按鈕
        },
        isShowSave: {
            type: Boolean,
            default: false,  // 預設為不顯示按鈕
        },
        viewType: {
            type: String,
            default: "",
        }
    });

    const emit = defineEmits<{
        'result': [val: Boolean],
        'close': [val: Boolean]
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const store = useStore();
    const rules = ref(RULES);
    //const isShow = ref(false);
    const loading = ref(false);
    const dialogVisible = ref(false);
    const visible = ref(false);
    const userInfoFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const userInfoForm = ref<UserInfoViewModel>({
        Id: 0,
        UserName: '',
        EnglishName: '',
        Account: '',
        Password: '',
        OnBoardDate: '',
        Status: true,
        GroupId: 0,
        CompanyId: 0
    });
    const groupItems = ref<SelectedOption[]>([]);
    const companyItems = ref<SelectedOption[]>([]);
    const statusItems = ref([
        { title: '啟用', value: true },
        { title: '停用', value: false }
    ]);

    watch(() => props.data, (newVal) => {
        //個人帳號管理
        //if (newVal) {
        //    userInfoForm.value = newVal;
        //    userInfoForm.value.OnBoardDate = formatDateToString(newVal.OnBoardDate, { pattern: 'YYYY-MM-DD' });
        //}
    });

    const userData = computed(() => {
        return store.state.UserData;
    });
   
    watchEffect(() => {
        //個人帳號管理，後台帳號管理-新增、編輯、
        if (props.viewType === "ADD") {
            userInfoForm.value = props.add;
        }
        else if (props.viewType === "EDIT") {
            userInfoForm.value = props.edit;
        }
        else {
            userInfoForm.value = userData.value;
        } 
        userInfoForm.value.OnBoardDate = formatDateToString(userInfoForm.value.OnBoardDate, { pattern: 'YYYY-MM-DD' });
        userInfoForm.value.GroupId = userInfoForm.value.GroupId ?? 0;
        userInfoForm.value.CompanyId = userInfoForm.value.CompanyId ?? 0;
    });
  
    const role = computed(() => {
        console.log('Page_UserForm:' + Number(store.getters.getUserGroup));
        return Number(store.getters.getUserGroup);
    });

    onMounted(async () => {
        await getGroup();     
        await getCompany();
    });

    const getGroup = async () => {
        const url = '/api/Main/Group';

        try {
            const response: ApiResponse<Group[]> = await get<Group[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.GroupName,
                        value: item.Id,
                    }));
                    groupItems.value = [{ text: '請選擇群組', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const getCompany = async () => {
        const url = '/api/Main/Company';

        try {
            const response: ApiResponse<Company[]> = await get<Company[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.CompanyName,
                        value: item.Id,
                    }));
                    companyItems.value = [{ text: '請選擇分公司', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const save = async () => {
        const { valid } = await userInfoFormRef.value?.validate();
        if (!valid) return;

        if (userInfoForm.value.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };
    const addData = async () => {
        const valid = await userInfoFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/UserInfo';
        const data = userInfoForm.value;

        try {
            const response: ApiResponse<any> = await post<any>(url, data);
            if (response.StatusCode === 201) {
                confirmResult(true);
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }

        loading.value = false;
    };

    const updateData = async () => {
        const valid = await userInfoFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/UserInfo';
        const data = userInfoForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            confirmResult(false);
            console.error(error.message);
        }

        loading.value = false;
    };

    const readonly = (content: string) => {
        switch (content) {
            case 'UserName':
            case 'Account':
                return true;
            case 'EnglishName':
            case 'Password':
                return role.value !== 3 ;
            case 'Status':
            case 'GroupId':
            case 'OnBoardDate':
            case 'CompanyId':
                return role.value !== 1 && role.value !== 2;
            default:
                return false ;
        }
    };

    const TextBoxReadonly = () => {        
        if (props.viewType === "ADD") {
            return false;
        }
        else {
            if (userData.value && userData.value.Id ) {
                return true;
            }
            else {
                return role.value !== 1 && role.value !== 2;
            }            
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
    };

    const closeDialog = () => {
        emit('close', !dialogVisible.value);
    };
</script>