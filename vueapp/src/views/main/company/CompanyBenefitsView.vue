<template>
    <BaseCard>
        <v-card-item class="pt-5">
            <v-row>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(起)</div>
                    <v-text-field v-model="DateS"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
                <v-col cols="3">
                    <div class="font-weight-bold">申請日期(迄)</div>
                    <v-text-field v-model="DateE"
                                  type="date"
                                  density="compact"
                                  variant="outlined"
                                  clearable>
                    </v-text-field>
                </v-col>
            </v-row>
            <div class="d-flex align-center gap-2 mt-5">
                <v-btn prepend-icon="mdi-magnify" color="primary" @click="searchItem" :loading="loading">
                    查詢
                </v-btn>
                <v-btn prepend-icon="mdi-plus" color="secondary" @click="addCompanyBenefits">
                    新增
                </v-btn>
                <v-btn prepend-icon="mdi-export-variant" color="secondary" @click="">
                    匯出
                </v-btn>

                <v-spacer></v-spacer>
                <div v-if="selected.length > 0">
                    <span>選取 {{ selected.length }} 筆</span>&nbsp;&nbsp;
                    <v-btn prepend-icon="mdi-delete-sweep" color="error" @click="deleteMulticompanyBenefits(selected)">
                        刪除
                    </v-btn>
                </div>
            </div>


            <v-card class="custom-outlined-card mt-8">
                <v-data-table v-model="selected"
                              :headers="headers"
                              :items="companyBenefitsData"
                              item-value="Id"
                              :sort-by="[{ key: 'MonthYear', order: 'desc' }]"
                              return-object
                              show-select>
                    <template v-slot:item.Action="{ item }">
                        <v-icon color="primary" class="me-2" @click="editCompanyBenefits(item)">mdi-lead-pencil</v-icon>
                        <v-icon color="primary" @click="detailCompanyBenefits(item)">mdi-file-multiple</v-icon>
                        <v-icon color="primary" class="me-2" @click="deleteCompanyBenefits(item.Id)">mdi-delete</v-icon>
                    </template>
                </v-data-table>
            </v-card>
        </v-card-item>

        <CompanyBenefitsDetailDialog v-model="companyBenefitsDetailDialog.visible"  :detail="companyBenefitsDetailDialog.detail" />
        <CompanyBenefitsEditDialog v-model="companyBenefitsEditDialog.visible" @result="companyBenefitsDialogResult" :add="companyBenefitsEditDialog.add" :edit="companyBenefitsEditDialog.edit"  @delete="deleteCompanyBenefits"  />
        <DeleteDialog v-model="deleteDialog.visible" @result="deleteDialogResult" :deleteParameter="deleteDialog.Id" />
        <MessageDialog v-model="messageDialog.visible" :title="messageDialog.title" :message="messageDialog.message" :iconConfig="messageDialog.iconConfig" />
    </BaseCard>
</template>


<script setup lang="ts">
    import { ref, onMounted } from 'vue';
    import { get, del, type ApiResponse } from '@/services/api';
    import { type CompanyBenefits, type CompanyBenefitsQueryViewModel, type CompanyBenefitsStatisticsViewModel ,type DeleteViewModel } from '@/types/apiInterface';
    import { type CompanyBenefitsEditDialogConfig, type CompanyBenefitsDetailDialogConfig, type DeleteDialogConfig, type MessageDialogConfig } from '@/types/vueInterface';

    import BaseCard from "@/components/BaseCard.vue";
    import MessageDialog from '@/components/MessageDialog.vue';
    import DeleteDialog from '@/components/DeleteDialog.vue';
    import CompanyBenefitsEditDialog from '@/components/main/company/CompanyBenefitsEditDialog.vue';
    import CompanyBenefitsDetailDialog from '@/components/main/company/CompanyBenefitsDetailDialog.vue';

  
    const actionMode = ref('');
    const loading = ref(false);
    const DateS = ref('');
    const DateE = ref('');
    const selected = ref<number[]>([]);
    const companyBenefitsData = ref<CompanyBenefitsStatisticsViewModel[] | null>([]);
    const defaultData = ref<CompanyBenefits>({
        Id: 0,
        Type: '',
        IEDate:'',
        ReceiptNumber: '',
        ProductName: '',
        ProductType: '',
        Price: 0,
        Memo: '',
        UserInfoId: 0
    });
    const headers = ref([
        { title: '月份', key: 'MonthYear' },
        { title: '出帳金額', key: 'Expense' },
        { title: '入帳金額', key: 'Income' },
        { title: '餘額', key: 'Balance', sortable: false },
        { title: '動作', key: 'Action', sortable: false, align:'center' }
    ]);
    const companyBenefitsDetailDialog = ref<CompanyBenefitsDetailDialogConfig>({
        visible: false,
        detail: null
    });
    const companyBenefitsEditDialog = ref<CompanyBenefitsEditDialogConfig>({
        visible: false,
        add: null,
        edit: null
    });
    const deleteDialog = ref<DeleteDialogConfig>({
        visible: false,
        Id: []
    });
    const messageDialog = ref<MessageDialogConfig>({
        visible: false,
        title: '',
        message: '',
        iconConfig: null,
    });


    onMounted(async () => {
        await searchItem();
    });

    const searchItem = async () => {
        const url = '/api/Main/CompanyBenefits/GetStatistics';
        const param: CompanyBenefitsQueryViewModel = {
            DateS: DateS.value,
            DateE: DateE.value,
            IEDate: ''
        };

        loading.value = true;

        try {
            const response: ApiResponse<CompanyBenefitsStatisticsViewModel[]> = await get<CompanyBenefitsStatisticsViewModel[]>(url, param);
            if (response.StatusCode === 200) {
                const data = response.Data;
                companyBenefitsData.value = data || [];
            } else {
                openErrorDialog(response.Message);
            }
        } catch (error: any) {
            openErrorDialog(error.message);
        }

        loading.value = false;
    };

    const deleteData = async (Id: number[]) => {
        const url = '/api/Main/CompanyBenefits';
        const data: DeleteViewModel = {
            Id: Id
        }

        try {
            const response: ApiResponse<any> = await del<any>(url, data);
            if (response.StatusCode === 200) {
                openSuccessDialog(`${actionMode.value}成功！`);
                await searchItem();
            }
            else {
                openErrorDialog(`${actionMode.value}失敗！`);
            }
        }
        catch (error: any) {
            openErrorDialog(error.Message);
        }
    };

    const addCompanyBenefits = () => {
        actionMode.value = '新增';
        companyBenefitsEditDialog.value.add = Object.assign({}, defaultData.value);
        companyBenefitsEditDialog.value.visible = true;
    };

    const editCompanyBenefits = (company: CompanyBenefitsStatisticsViewModel) => {
        actionMode.value = '更新';
        companyBenefitsEditDialog.value.edit = company;
        companyBenefitsEditDialog.value.visible = true;
    };

    const detailCompanyBenefits = (company: CompanyBenefitsStatisticsViewModel) => {
        actionMode.value = '檢視';
        companyBenefitsDetailDialog.value.detail = company;
        companyBenefitsDetailDialog.value.visible = true;
    };

    const deleteCompanyBenefits = (Id: number) => {
        actionMode.value = '刪除';
        deleteDialog.value.Id = [Id];
        deleteDialog.value.visible = true;
    };

    const deleteMultiCompanyBenefits = (selected: CompanyBenefits[]) => {
        if (selected.length > 0) {
            actionMode.value = '刪除';
            deleteDialog.value.Id = selected.map(i => i.Id);
            deleteDialog.value.visible = true;
        }
    };

    const deleteDialogResult = async (Id: number[]) => {
        if (Id) {
            deleteData(Id);
        }
    };

    const companyBenefitsDialogResult = async (isSuccess: boolean) => {
        if (isSuccess) {
            await searchItem();
            openSuccessDialog(`${actionMode.value}成功！`);
        }
        else {
            openErrorDialog(`${actionMode.value}失敗！`);
        }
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
