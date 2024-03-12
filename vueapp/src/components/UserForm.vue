<template>
    <v-form ref="userInfoFormRef">
        <v-row>
            <v-col cols="6">
                <div class="font-weight-bold">姓名</div>
                <v-text-field v-model="userInfoForm.UserName"
                              :rules="readonly('UserName') ? [] :rules.required"
                              :readonly="readonly('UserName')"
                              :bg-color="readonly('UserName') ? 'grey-lighten-3' : ''"
                              :clearable="!readonly('UserName')"
                              placeholder="請填寫中文全名"
                              density="compact"
                              variant="outlined">
                </v-text-field>
            </v-col>
            <v-col cols="6">
                <div class="font-weight-bold">英文名字</div>
                <v-text-field v-model="userInfoForm.EnglishName"
                              :rules="readonly('EnglishName') ? [] :rules.required"
                              :readonly="readonly('EnglishName')"
                              :bg-color="readonly('EnglishName') ? 'grey-lighten-3' : ''"
                              :clearable="!readonly('EnglishName')"
                              placeholder="請填寫英文名"
                              density="compact"
                              variant="outlined">
                </v-text-field>
            </v-col>
            <v-col cols="6">
                <div class="font-weight-bold">帳號</div>
                <v-text-field v-model="userInfoForm.Account"
                              :rules="readonly('Account') ? [] :rules.required"
                              :readonly="readonly('Account')"
                              :bg-color="readonly('Account') ? 'grey-lighten-3' : ''"
                              :clearable="!readonly('Account')"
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
                              :readonly="readonly('Password')"
                              :bg-color="readonly('Password') ? 'grey-lighten-3' : ''"
                              :clearable="!readonly('Password')"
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
        </v-row>
    </v-form>
    <div class="d-flex justify-center gap-2 mt-5">
        <v-btn color="secondary" variant="flat" size="large" :loading="loading" @click="save">儲存</v-btn>
        <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog"  v-show="isShow">關閉</v-btn>
    </div>
</template>


<script setup lang="ts">
    import { ref, watch, onMounted, computed, watchEffect } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type UserInfo, type UserInfoViewModel, type Group } from '@/types/apiInterface';
    import { formatDateToString } from '@/utils/momentUtils';
    import { useStore } from 'vuex';
    
    const store = useStore();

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
        type: {
            type: String,
            default: '',
        }
    });

    const emit = defineEmits<{
        'result': [val: Boolean],
        'close': [val: Boolean]
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    };

    const rules = ref(RULES);
    const isShow = ref(false);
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
        GroupId: 0
    });
    const groupItems = ref<SelectedOption[]>([]);
    const statusItems = ref([
        { title: '啟用', value: true },
        { title: '停用', value: false }
    ]);

    watch(() => props.data, (newVal) => {
        if (newVal) {
            userInfoForm.value = newVal;
            userInfoForm.value.OnBoardDate = formatDateToString(newVal.OnBoardDate, { pattern: 'YYYY-MM-DD' });
        }
    });


    watchEffect(() => {
        if (props.type.indexOf('新增使用者') > -1) {
            if (props.add) {
                userInfoForm.value = props.add;
                userInfoForm.value.GroupId = props.add.GroupId ?? 0;
                isShow.value = true;
            }
        }
        else {
            if (props.edit) {
                userInfoForm.value = props.edit;
                userInfoForm.value.OnBoardDate = formatDateToString(props.edit.OnBoardDate, { pattern: 'YYYY-MM-DD' });
                userInfoForm.value.GroupId = props.edit.GroupId ?? 0;
                isShow.value = true;
            }
        }
    });
  

    onMounted(async () => {
        await getGroup();              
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

    const save = () => {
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

    const role = computed(() => {
        return Number(store.state.Role);
    });

    const readonly = (content: string) => {
        if (props.type.indexOf('新增使用者') > -1 && role.value !== 3) {
            return false;
        }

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
                return role.value !== 1 && role.value !== 2;
            default:
                return false ;
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
    };

    const closeDialog = () => {
        emit('close', !dialogVisible.value);
    };
</script>