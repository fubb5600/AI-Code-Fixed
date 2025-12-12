<template>
    <v-dialog v-model="dialogVisible" max-width="600px" persistent>
        <v-card>
            <v-card-title class="d-flex align-center ma-2">
                <v-icon class="mr-2" icon="mdi-checkbox-marked-outline" color="secondary"></v-icon>
                <span class="text-h8 font-weight-bold text-secondary" align-center>{{ formTitle }}</span>
                <v-spacer></v-spacer>
                <v-btn icon="mdi-close" @click="closeDialog" variant="plain"></v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-card-text>
                <v-form ref="annualFormRef">
                    <v-container>
                        <v-row no-gutters>
                            <v-col cols="12">
                                <div class="font-weight-bold">員工</div>
                                <v-select v-model="annualForm.UserInfoId"
                                          :items="userItems"
                                          :rules="rules.required"
                                          item-title="text"
                                          item-value="value"
                                          density="compact"
                                          variant="outlined">
                                </v-select>
                            </v-col>
                            <v-col cols="12">
                                <div>目前特休天數</div>
                                <v-text-field v-model="annualForm.AnnualLeaveDays" density="compact" variant="outlined" readonly></v-text-field>
                            </v-col>
                            <v-col cols="12">
                                <div>結算日期(起)</div>
                                <v-text-field v-model="annualForm.SettlementDateS"
                                              :rules="rules.required"
                                              density="compact"
                                              placeholder="請填寫"
                                              type="date"
                                              variant="outlined"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="12">
                                <div>結算日期(迄)</div>
                                <v-text-field v-model="annualForm.SettlementDateE"
                                              :rules="rules.required"
                                              density="compact"
                                              placeholder="請填寫結算日期(起)"
                                              type="date"
                                              variant="outlined"
                                              clearable></v-text-field>
                            </v-col>
                            <v-col cols="12">
                                <div>欲添加特休天數</div>
                                <v-text-field v-model="SetAnnualLeaveDays" :rules="rules.required4" density="compact" variant="outlined" clearable></v-text-field>
                            </v-col>

                            <v-col cols="12">
                                <div>說明自定義原因</div>
                                <v-text-field v-model="annualForm.Memo" :rules="rules.required" placeholder="說明" density="compact" variant="outlined" clearable></v-text-field>
                            </v-col>
                        </v-row>
                    </v-container>
                </v-form>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat" :loading="loading" @click="save">儲存</v-btn>
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch, onMounted } from 'vue';
    import { get, post, del, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type AnnualLeaveDaysViewModel, type UserInfo } from '@/types/apiInterface';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => AnnualLeaveDaysViewModel | null,
            default: null,
        },
        annual: {
            type: Object as any,
            default: null,
        }
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();

    interface SelectedOption {
        text: string;
        value: number | null;
    }

    const formTitle = ref('');
    const dialogVisible = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const SetAnnualLeaveDays = ref(0);
    const userItems = ref<SelectedOption[]>([]);
    const annualFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const annualForm = ref<AnnualLeaveDaysViewModel>({
        Id: 0,
        SettlementDateS: '',
        SettlementDateE: '',
        AnnualLeaveDays: 0,
        Memo: '',
        Status: true,
        UserInfoId: 0
    });


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增特休假天數";
            annualForm.value = newVal;
        }
    });

    watch(() => annualForm.value.UserInfoId, (newVal) => {
        if (newVal) {
            if (props.annual) {
                const annualInfo = props.annual.find((item: any) => item.id === newVal)
                if (annualInfo) {
                    annualForm.value.AnnualLeaveDays = annualInfo.day;
                }
            }            
        }
    });



    onMounted(async () => {
        await getUser();
    });

    const getUser = async () => {
        const url = '/api/Main/UserInfo';
        const param = { Id: annualForm.value.UserInfoId };

        try {
            const response: ApiResponse<UserInfo[]> = await get<UserInfo[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.EnglishName,
                        value: item.Id,
                    }));
                    userItems.value = [{ text: '請選擇員工', value: 0 }, ...options];
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const save = async () => {
        const { valid } = await annualFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;


        const url = '/api/Main/AnnualLeave';
        const data = {
            ...annualForm.value,
            AnnualLeaveDays: Number(SetAnnualLeaveDays.value)
        };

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

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/Settlement';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.log(error.message);
            confirmResult(false);
        }
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
