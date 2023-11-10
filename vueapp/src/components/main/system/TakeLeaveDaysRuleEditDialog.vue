<template>
    <v-dialog v-model="dialogVisible" max-width="600px" persistent>
        <v-card>
            <template v-slot:title>
                <v-icon icon="mdi-checkbox-marked-outline"
                        size="24"
                        color="secondary"
                        class="me-1 pb-1"></v-icon>
                <span class="text-h6 font-weight-bold" style="color: #199dba;">{{ formTitle }}</span>
            </template>

            <v-divider class="mt-3"></v-divider>

            <v-card-text>
                <v-form ref="leaveDaysRuleFormRef">
                    <v-container>
                        <v-row no-gutters>
                            <v-col cols="12">
                                <div class="text-subtitle-1 text-medium-emphasis">假別</div>
                                <v-select v-model="leaveDaysRuleForm.TakeLeaveTypeId"
                                          :rules="rules.required"
                                          :items="leaveItems"
                                          item-title="text"
                                          item-value="value"
                                          density="compact"
                                          variant="outlined"></v-select>
                            </v-col>
                            <v-col cols="6">
                                <div class="text-subtitle-1 text-medium-emphasis">天數</div>
                                <v-text-field v-model="leaveDaysRuleForm.Days"
                                              placeholder="請填寫天數"
                                              density="compact"
                                              variant="outlined"
                                              suffix="日"
                                              @change="getLeaveDaysRuleHours">
                                </v-text-field>
                            </v-col>
                            <v-col cols="6">
                                <div class="text-subtitle-1 text-medium-emphasis">時數</div>
                                <v-text-field v-model="leaveDaysRuleForm.Hours"
                                              placeholder="請填寫時數"
                                              variant="outlined"
                                              density="compact"
                                              suffix="時" readOnly>
                                </v-text-field>
                            </v-col>
                            <v-col cols="12">
                                <div class="text-subtitle-1 text-medium-emphasis">說明</div>
                                <v-text-field v-model="leaveDaysRuleForm.Description"
                                              placeholder="請填寫假別說明"
                                              density="compact"
                                              variant="outlined"
                                              counter
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="12">
                                <div class="text-subtitle-1 text-medium-emphasis">可預支</div>
                                <v-text-field v-model="leaveDaysRuleForm.AdvanceLeave"
                                              placeholder="請填寫不設限或可預支數字"
                                              density="compact"
                                              variant="outlined"
                                              counter
                                              clearable>
                                </v-text-field>
                            </v-col>
                            <v-col cols="12">
                                <div class="text-subtitle-1 text-medium-emphasis">給薪標準</div>
                                <v-select v-model="leaveDaysRuleForm.SalaryStandard"
                                          :items="standerItems"
                                          item-title="text"
                                          item-value="value"
                                          density="compact"
                                          variant="outlined">
                                </v-select>
                            </v-col>
                            <v-col cols="12">
                                <div class="text-subtitle-1 text-medium-emphasis">備註</div>
                                <v-textarea v-model="leaveDaysRuleForm.Memo"
                                            :rules="rules.required2"
                                            variant="outlined"
                                            placeholder="...請填寫"
                                            clearable
                                            clear-icon="mdi-close-circle">
                                </v-textarea>
                            </v-col>
                        </v-row>
                    </v-container>
                </v-form>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="flat"  :loading="loading" @click="save">儲存</v-btn>
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, onMounted, watch, defineProps, defineEmits } from 'vue';
    import { get, post, put, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type TakeLeaveDaysRuleViewModel, type TakeLeaveDaysRule, type TakeLeaveType} from '@/types/apiInterface';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add:{
            type: Object as () => TakeLeaveDaysRule | null,
            default: null,
        },
        edit: {
            type: Object as () => TakeLeaveDaysRule | null,
            default: null,
        },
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
    const leaveDaysRuleFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const leaveDaysRuleForm = ref<TakeLeaveDaysRuleViewModel>({
        Id: 0,
        Days: 0,
        Hours: 0,
        Description: '',
        SalaryStandard: '',
        AdvanceLeave: '',
        Memo: '',
        TakeLeaveTypeId: 5
    });
    const leaveItems = ref<SelectedOption[]>([]);
    const standerItems = ref(['正常給薪', '不支薪', '30日內半薪','半薪','其他']);

    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        initializeAnnualForm(newVal);
    });

    watch(() => props.edit, (newVal) => {
        initializeAnnualForm(newVal);
    });

    const initializeAnnualForm = (data: any) => {
        if (data) {
            if (data.Id === 0) {
                formTitle.value = "新增假別設定";
                leaveDaysRuleForm.value = data;
                leaveDaysRuleForm.value.SalaryStandard = '請選擇給薪標準';
            }
            else if (data.Id > 0) {
                formTitle.value = "編輯假別設定";
                leaveDaysRuleForm.value = data;
            }
        }
    };


    onMounted(async () => {
        await getTakeLeaveType();
    });


    const getTakeLeaveType = async () => {
        const url = '/api/Main/TakeLeaveType';

        try {
            const response: ApiResponse<TakeLeaveType[]> = await get<TakeLeaveType[]>(url);
            if (response.StatusCode === 200) {
                const data = response.Data;
                if (data != null) {
                    const options: SelectedOption[] = data.map((item) => ({
                        text: item.TypeName,
                        value: item.Id,
                    }));
                    leaveItems.value = [{ text: '請選擇假別', value: 0 }, ...options]; 
                }
            } else {
                console.log(response.Message);
            }
        } catch (error: any) {
            console.log(error.message);
        }
    };

    const getLeaveDaysRuleHours = () => {
        if (leaveDaysRuleForm.value.Days > 0) {
            leaveDaysRuleForm.value.Hours = (leaveDaysRuleForm.value.Days * 8).toString();
        }
        else {
            leaveDaysRuleForm.value.Hours = '';
        }
    };
    
    const save = () => {
        if (props.add?.Id === 0) {
            addData();
        }
        else {
            updateData();
        }
    };

    const addData = async () => {
        const valid = await leaveDaysRuleFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/TakeLeaveDaysRule';
        const data = leaveDaysRuleForm.value;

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
        const valid = await leaveDaysRuleFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;

        const url = '/api/Main/TakeLeaveDaysRule';
        const data = leaveDaysRuleForm.value;

        try {
            const response: ApiResponse<any> = await put<any>(url, data);
            if (response.StatusCode === 200) {
                confirmResult(true);
            } else {
                confirmResult(false);
            }
        } catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
        loading.value = false;
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        emit('update:modelValue', !dialogVisible.value);
    };
</script>


<style>
    .form-row {
        display: flex;
        align-items: center;
    }

    .label {
        margin-right: 8px; /* 調整標籤與元素之間的間距 */
    }
</style>