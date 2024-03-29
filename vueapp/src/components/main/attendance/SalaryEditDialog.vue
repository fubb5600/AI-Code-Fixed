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
                <v-form ref="settleFormRef">
                    <v-container>
                        <v-row no-gutters>
                            <v-col cols="12">
                                <div class="font-weight-medium">特休剩餘時數</div>
                                <v-text-field v-model="UnUsed"
                                              density="compact"
                                              variant="outlined"
                                              readonly></v-text-field>
                            </v-col>
                        </v-row>

                        <row class="d-flex align-center gap-2 mt-5">
                            <v-btn color="primary" variant="flat" size="large" prepend-icon="mdi-plus" @click="addSalary">薪資轉換</v-btn>
                        </row>

                        <v-row class="mt-5"  v-show="isShow">
                            <v-col cols="3">
                                <div>特休時數</div>
                                <v-text-field v-model="salaryForm.SettlementHour" :rules="rules.required4"  density="compact" variant="outlined" clearable></v-text-field>
                            </v-col>
                            <v-col cols="3">
                                <div>金額</div>
                                <v-text-field v-model="salaryForm.Price" :rules="rules.required" placeholder="請輸入金額" density="compact" variant="outlined" clearable></v-text-field>
                            </v-col>
                            <v-col cols="4">
                                <div>備註</div>
                                <v-text-field v-model="salaryForm.Memo" placeholder="備註" density="compact" variant="outlined" clearable></v-text-field>
                            </v-col>
                            <v-col>
                                <v-btn class="mt-6" color="primary" variant="flat" :loading="loading" @click="save">儲存</v-btn>
                            </v-col>
                        </v-row>

                        <v-data-table :headers="headers"
                                      :items="settleData">
                            <template v-slot:top>
                                <v-toolbar flat>
                                    <v-toolbar-title> {{ EnglishName }} 薪資轉換明細表</v-toolbar-title>
                                </v-toolbar>
                            </template>
                            <template v-slot:item.SettlementAmount="{ item }">
                                <td>{{ item.SettlementHour * item.Price }}</td>
                            </template>
                            <template v-slot:item.Action="{ item }">
                                <v-icon size="small" @click="deleteData([item.Id])"> mdi-delete </v-icon>
                            </template>
                        </v-data-table>
                    </v-container>
                </v-form>
            </v-card-text>
            <v-card-actions class="justify-end bg-warning px-6 py-5">
                <v-btn color="secondary" variant="outlined" @click="closeDialog">關閉</v-btn>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>

<script setup lang="ts">
    import { ref, watch } from 'vue';
    import { post, del, type ApiResponse } from '@/services/api';
    import { RULES } from '@/constants/constants';
    import { type AnnualLeaveViewModel, type SettlementViewModel, type DeleteViewModel } from '@/types/apiInterface';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => AnnualLeaveViewModel | null,
            default: null,
        },
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();


    const formTitle = ref('');
    const dialogVisible = ref(false);
    const isShow = ref(false);
    const loading = ref(false);
    const rules = ref(RULES);
    const UnUsed = ref('');
    const EnglishName = ref('');
    const settleFormRef = ref<HTMLFormElement | null>(null); //用ref獲取DOM元素定義寫法
    const settleData = ref<SettlementViewModel[] | null>([]);
    const salaryForm = ref<SettlementViewModel>({
        Id: 0,
        SettlementAmount: 0,
        SettlementHour: 0,
        Memo: '',
        UserInfoId: 0,
        Price: 0
    });
    const defaultData = ref<SettlementViewModel>({
        Id: 0,
        SettlementAmount: 0,
        SettlementHour: 0,
        Memo: '',
        UserInfoId: 0,
        Price: 0
    });
    const headers = ref([
        { title: '特休時數', key: 'SettlementHour' },
        { title: '金額', key: 'Price', sortable: false },
        { title: '總額', key: 'SettlementAmount', sortable: false },
        { title: '備註', key: 'Memo', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align: 'center' },
    ]);
    



    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "特休假轉換薪資";
            EnglishName.value = newVal.EnglishName;
            UnUsed.value = newVal.UnUseHours;
            settleData.value = newVal.Settlements != null ? newVal.Settlements : [];
            salaryForm.value.UserInfoId = newVal.UserInfoId;
        }
    });



    const save = async () => {
        const { valid } = await settleFormRef.value?.validate();
        if (!valid) return;

        loading.value = true;


        const url = '/api/Main/Settlement';
        const data = {
            ...salaryForm.value,
            SettlementAmount: salaryForm.value.SettlementHour * salaryForm.value.Price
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

    const addSalary = () => {
        isShow.value = true;
        salaryForm.value = Object.assign({}, defaultData.value);
    };

    const confirmResult = (bool: boolean) => {
        emit('result', bool);
        closeDialog();
    };

    const closeDialog = () => {
        isShow.value = false;
        emit('update:modelValue', !dialogVisible.value);
    };
</script>
