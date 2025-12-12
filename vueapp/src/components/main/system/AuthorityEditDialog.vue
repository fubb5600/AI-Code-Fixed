<template>
    <v-dialog v-model="dialogVisible" max-width="800px">
        <v-card>
            <v-card-title>
                <span class="headline">群組資訊</span>
            </v-card-title>
            <v-card-text>
                <v-container grid-list-md>
                    <div class="row">
                        <div class="col-md-6">
                            <span>群組角色</span>
                            <v-text-field v-model="groupName"
                                          density="compact"
                                          variant="outlined"
                                          readonly>
                            </v-text-field>
                        </div>
                    </div>
                    <span>權限設定</span>
                    <v-expansion-panels>
                        <v-expansion-panel>
                            <v-expansion-panel-title>基本資料管理</v-expansion-panel-title>
                            <v-expansion-panel-text>
                                <v-expansion-panels>
                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            個人帳號管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in authOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>

                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            個人資料管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in personalOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>
                                </v-expansion-panels>
                            </v-expansion-panel-text>
                        </v-expansion-panel>
                        <v-expansion-panel>
                            <v-expansion-panel-title>考勤資料管理</v-expansion-panel-title>
                            <v-expansion-panel-text>
                                <v-expansion-panels>
                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            請休管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in takeLeaveOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>

                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            特休管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in annualLeaveOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>

                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            外勤管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in fieldOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>
                                </v-expansion-panels>
                            </v-expansion-panel-text>
                        </v-expansion-panel>
                        <v-expansion-panel>
                            <v-expansion-panel-title>用印申請管理</v-expansion-panel-title>
                            <v-expansion-panel-text>
                                <v-expansion-panels>
                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            用印申請管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in stampOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>
                                </v-expansion-panels>
                            </v-expansion-panel-text>
                        </v-expansion-panel>
                        <v-expansion-panel>
                            <v-expansion-panel-title>費用申請管理</v-expansion-panel-title>
                            <v-expansion-panel-text>
                                <v-expansion-panels>
                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            費用申請管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in feeOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>
                                </v-expansion-panels>
                            </v-expansion-panel-text>
                        </v-expansion-panel>
                        <v-expansion-panel>
                            <v-expansion-panel-title>公司福利管理</v-expansion-panel-title>
                            <v-expansion-panel-text>
                                <v-expansion-panels>
                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            福利金管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in benefitsOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>
                                </v-expansion-panels>
                            </v-expansion-panel-text>
                        </v-expansion-panel>
                        <v-expansion-panel>
                            <v-expansion-panel-title>系統後臺管理</v-expansion-panel-title>
                            <v-expansion-panel-text>
                                <v-expansion-panels>
                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            行事曆設定管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in calendarOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>

                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            用印管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in stampUseOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>

                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                           公告管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in announceOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>

                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                           帳號管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in accountOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>

                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                           權限設定管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in authorityOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>

                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            外勤地點管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in fieldLocationOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>

                                    <v-expansion-panel>
                                        <v-expansion-panel-title>
                                            專案名稱管理
                                        </v-expansion-panel-title>
                                        <v-expansion-panel-text>
                                            <div class="col-md-12">
                                                <v-checkbox v-for="item in projectOptions" v-model="authList" :label="item.label" :value="item.value" :key="item.value"></v-checkbox>
                                            </div>
                                        </v-expansion-panel-text>
                                    </v-expansion-panel>
                                </v-expansion-panels>
                            </v-expansion-panel-text>
                        </v-expansion-panel>
                    </v-expansion-panels>
                </v-container>
            </v-card-text>
            <v-card-actions>
                <v-spacer></v-spacer>
                <!--<v-btn color="secondary"  @click="closeDialog">關閉</v-btn>-->
                <!--<v-btn color="secondary" @click="save">儲存</v-btn>-->
                <div class="d-flex justify-center gap-2 mt-5">
                    <v-btn color="secondary" variant="flat" size="large" @click="save">儲存</v-btn>
                    <v-btn color="secondary" variant="outlined" size="large" @click="closeDialog">關閉</v-btn>
                </div>
            </v-card-actions>
        </v-card>
    </v-dialog>
</template>



<script setup lang="ts">
    import { ref, watch } from 'vue';
    import { post, del, type ApiResponse } from '@/services/api';
    import { type Group, type AuthorityViewModel, type DeleteViewModel } from '@/types/apiInterface';


    const props = defineProps({
        modelValue: {
            type: Boolean,
            required: true,
        },
        add: {
            type: Object as () => Group | null,
            default: null,
        },
        edit: {
            type: Object as () => Group | null,
            default: null,
        },
    });

    const emit = defineEmits<{
        'update:modelValue': [val: Boolean],
        'result': [val: Boolean],
    }>();


    const formTitle = ref('');
    const dialogVisible = ref(false);
    const loading = ref(false);
    const primaryKey = ref(0); // 預設
    const groupName = ref('');
    const authList = ref<number[]>([]);
    const authorityForm = ref<AuthorityViewModel>();
    const groupFormData = ref<Group>({
        Id: 0,
        GroupName: '',
        Authority: []
    });
    const authOptions = ref([
        { label: '新增', value: 1 },
        { label: '編輯', value: 2 },
        { label: '刪除', value: 3 },
        { label: '匯出', value: 4 }
    ]);
    const personalOptions = ref([
        { label: '新增', value: 5 },
        { label: '編輯', value: 6 },
        { label: '刪除', value: 7 },
        { label: '匯出', value: 8 }
    ]);
    const takeLeaveOptions = ref([
        { label: '新增', value: 9 },
        { label: '編輯', value: 10 },
        { label: '刪除', value: 11 },
        { label: '匯出', value: 12 },
        { label: '審核', value: 13 }
    ]);
    const annualLeaveOptions = ref([
        { label: '新增', value: 14 },
        { label: '編輯', value: 15 },
        { label: '刪除', value: 16 },
        { label: '匯出', value: 17 },
        { label: '審核', value: 18 },
        { label: '特休管理(管理者)', value: 67 }
    ]);
    const fieldOptions = ref([
        { label: '新增', value: 19 },
        { label: '編輯', value: 20 },
        { label: '刪除', value: 21 },
        { label: '匯出', value: 22 },
        { label: '外勤管理(管理者)', value: 68 },
        { label: '統計表', value: 69 }
    ]);
    const stampOptions = ref([
        { label: '新增', value: 23 },
        { label: '編輯', value: 24 },
        { label: '刪除', value: 25 },
        { label: '匯出', value: 26 },
        { label: '審核', value: 27 },
        { label: '檢視', value: 70 }
    ]);
    const feeOptions = ref([
        { label: '新增', value: 28 },
        { label: '編輯', value: 29 },
        { label: '刪除', value: 30 },
        { label: '匯出', value: 31 },
        { label: '審核', value: 32 },
        { label: '撥款審核', value: 33 },
        { label: '統計表', value: 34 },
        { label: '檢視', value: 71 }
    ]);
    const benefitsOptions = ref([
        { label: '新增', value: 35 },
        { label: '編輯', value: 36 },
        { label: '刪除', value: 37 },
        { label: '匯出', value: 38 },
        { label: '檢視', value: 39 }
    ]);
    const stampUseOptions = ref([
        { label: '新增用印類別', value: 40 },
        { label: '新增文書類別', value: 41 },
        { label: '編輯用印類別', value: 42 },
        { label: '編輯文書類別', value: 43 },
        { label: '刪除用印類別', value: 44 },
        { label: '刪除文書類別', value: 45 },
        { label: '匯出用印類別', value: 46 },
        { label: '匯出文書類別', value: 47 }
    ]);
    const announceOptions = ref([
        { label: '新增', value: 48 },
        { label: '編輯', value: 49 },
        { label: '刪除', value: 50 },
        { label: '匯出', value: 51 }
    ]);
    const accountOptions = ref([
        { label: '新增', value: 52 },
        { label: '編輯', value: 53 },
        { label: '刪除', value: 54 },
        { label: '匯出', value: 55 }
    ]);
    const authorityOptions = ref([
       // { label: '新增', value: 56 },
        { label: '編輯', value: 57 },
        { label: '刪除', value: 58 }
    ]);
    const fieldLocationOptions = ref([
        { label: '新增', value: 59 },
        { label: '編輯', value: 60 },
        { label: '刪除', value: 61 },
        { label: '匯出', value: 62 }
    ]);
    const projectOptions = ref([
        { label: '新增', value: 63 },
        { label: '編輯', value: 64 },
        { label: '刪除', value: 65 },
        { label: '匯出', value: 66 }
    ]);
    


    watch(() => props.modelValue, (newVal) => {
        dialogVisible.value = newVal;
    });

    watch(() => props.add, (newVal) => {
        if (newVal) {
            formTitle.value = "新增角色權限";
            groupFormData.value = newVal;
        }
    });

   
    watch(() => props.edit, (newVal) => {
        if (newVal) {
            formTitle.value = "編輯角色權限";
            primaryKey.value = newVal.Id;
            groupFormData.value = newVal;
            groupName.value = newVal.GroupName;

            authList.value = newVal.Authority != null ? newVal.Authority.map(item => item.PageFunctionID) : [];
        }
    });
    

    const save = () =>  {
        if (primaryKey.value === 0) {
            addData();
        }
        else {
            deleteData();
        }
    };

    const addData = async () => {
        loading.value = true;

        const url = '/api/Main/Authority';
        const data = authorityForm.value;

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

    const deleteData = async () => {
        const url = '/api/Main/Authority';
        const data: DeleteViewModel = {
            Id: [groupFormData.value.Id]
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                let datas = createDataList();
                await addData();
            }
            else {
                confirmResult(false);
            }
        }
        catch (error: any) {
            console.error(error.message);
            confirmResult(false);
        }
    };

    const createDataList = () => {
        const datas = [];
        for (let index = 0; index < authList.value.length; index++) {
            let data = authList.value[index];
            datas.push(data);
        }

       return authorityForm.value = {
            GroupId: groupFormData.value.Id,
            AuthList: datas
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