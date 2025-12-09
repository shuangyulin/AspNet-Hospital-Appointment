<template>
	<div class="add-update-preview">
		<el-form
			class="add-update-form"
			ref="ruleForm"
			:model="ruleForm"
			:rules="rules"
			label-width="120px"
			>
			<el-form-item class="add-item" label="科室名称" prop="keshimingcheng">
				<el-input v-model="ruleForm.keshimingcheng" 
					placeholder="科室名称" clearable :disabled=" false  ||ro.keshimingcheng"></el-input>
			</el-form-item>
			<el-form-item class="add-item"  label="科室分类" prop="keshifenlei">
				<el-select v-model="ruleForm.keshifenlei" placeholder="请选择科室分类" :disabled=" false  ||ro.keshifenlei" >
					<el-option
						v-for="(item,index) in keshifenleiOptions"
						:key="index"
						:label="item"
						:value="item">
					</el-option>
				</el-select>
			</el-form-item>
			<el-form-item class="add-item" label="头像" v-if="type!='cross' || (type=='cross' && !ro.touxiang)" prop="touxiang">
				<file-upload
					tip="点击上传头像"
					action="file/upload"
					:limit="3"
					:multiple="true"
					:fileUrls="ruleForm.touxiang?ruleForm.touxiang:''"
					@change="touxiangUploadChange"
					></file-upload>
			</el-form-item>
			<el-form-item class="add-item" v-else label="头像" prop="touxiang">
				<img v-if="ruleForm.touxiang.substring(0,4)=='http'" class="upload-img" v-bind:key="index" :src="ruleForm.touxiang.split(',')[0]">
				<img v-else class="upload-img" v-bind:key="index" v-for="(item,index) in ruleForm.touxiang.split(',')" :src="baseUrl+item">
			</el-form-item>
			<el-form-item class="add-item" label="挂号时间" prop="guahaoshijian">
				<el-date-picker
					:disabled=" false  ||ro.guahaoshijian"
					value-format="yyyy-MM-dd HH:mm:ss"
					v-model="ruleForm.guahaoshijian" 
					type="datetime"
					placeholder="挂号时间">
				</el-date-picker>
			</el-form-item>
			<el-form-item class="add-item" label="挂号费" prop="guahaofei">
				<el-input v-model.number="ruleForm.guahaofei" 
					placeholder="挂号费" clearable :disabled="true  ||ro.guahaofei"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="就诊日期" prop="jiuzhenriqi">
				<el-date-picker
					:disabled=" false  ||ro.jiuzhenriqi"
					value-format="yyyy-MM-dd HH:mm:ss"
					v-model="ruleForm.jiuzhenriqi" 
					type="datetime"
					:picker-options="jiuzhenriqiPickerOptions"
					placeholder="就诊日期">
				</el-date-picker>
			</el-form-item>
			<el-form-item class="add-item"  label="挂号号源" prop="shengyuhaoyuan">
				<el-select v-model="ruleForm.shengyuhaoyuan" placeholder="请选择挂号号源" :disabled=" false  ||ro.shengyuhaoyuan" >
					<el-option
						v-for="(item,index) in shengyuhaoyuanOptions"
						:key="index"
						:label="item"
						:value="item">
					</el-option>
				</el-select>
			</el-form-item>
			<el-form-item class="add-item" label="医生账号" prop="yishengzhanghao">
				<el-input v-model="ruleForm.yishengzhanghao" 
					placeholder="医生账号" clearable :disabled=" false  ||ro.yishengzhanghao"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="医生姓名" prop="yishengxingming">
				<el-input v-model="ruleForm.yishengxingming" 
					placeholder="医生姓名" clearable :disabled=" false  ||ro.yishengxingming"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="职称" prop="zhicheng">
				<el-input v-model="ruleForm.zhicheng" 
					placeholder="职称" clearable :disabled=" false  ||ro.zhicheng"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="患者账号" prop="huanzhezhanghao">
				<el-input v-model="ruleForm.huanzhezhanghao" 
					placeholder="患者账号" clearable :disabled=" false  ||ro.huanzhezhanghao"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="患者姓名" prop="huanzhexingming">
				<el-input v-model="ruleForm.huanzhexingming" 
					placeholder="患者姓名" clearable :disabled=" false  ||ro.huanzhexingming"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="患者电话" prop="huanzhedianhua">
				<el-input v-model="ruleForm.huanzhedianhua" 
					placeholder="患者电话" clearable :disabled=" false  ||ro.huanzhedianhua"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="年龄" prop="nianling">
				<el-input v-model="ruleForm.nianling" 
					placeholder="年龄" clearable :disabled=" false  ||ro.nianling"></el-input>
			</el-form-item>
			<el-form-item class="add-item" label="就诊卡号" prop="jiuzhenkahao">
				<el-input v-model="ruleForm.jiuzhenkahao" 
					placeholder="就诊卡号" clearable :disabled=" false  ||ro.jiuzhenkahao"></el-input>
			</el-form-item>

			<el-form-item class="add-btn-item">
				<el-button class="submitBtn"  type="primary" @click="onSubmit">
					<span class="icon iconfont icon-kaitongfuwu"></span>
					<span class="text">提交</span>
				</el-button>
				<el-button class="closeBtn" @click="back()">
					<span class="icon iconfont icon-shanchu1"></span>
					<span class="text">取消</span>
				</el-button>
			</el-form-item>
		</el-form>
	</div>
</template>

<script>
	export default {
		data() {
			return {
				id: '',
				baseUrl: '',
				ro:{
					keshimingcheng : false,
					keshifenlei : false,
					touxiang : false,
					guahaoshijian : false,
					guahaofei : false,
					jiuzhenriqi : false,
					caozuozhuangtai : false,
					shengyuhaoyuan : false,
					yishengzhanghao : false,
					yishengxingming : false,
					zhicheng : false,
					huanzhezhanghao : false,
					huanzhexingming : false,
					huanzhedianhua : false,
					nianling : false,
					jiuzhenkahao : false,
					ispay : false,
				},
				type: '',
				userTableName: localStorage.getItem('UserTableName'),
				ruleForm: {
					keshimingcheng: '',
					keshifenlei: '',
					touxiang: '',
					guahaoshijian: '',
					guahaofei: '',
					jiuzhenriqi: '',
					caozuozhuangtai: '待操作' ,
					shengyuhaoyuan: '',
					yishengzhanghao: '',
					yishengxingming: '',
					zhicheng: '',
					huanzhezhanghao: '',
					huanzhexingming: '',
					huanzhedianhua: '',
					nianling: '',
					jiuzhenkahao: '',
				},
				keshifenleiOptions: [],
				caozuozhuangtaiOptions: [],
				shengyuhaoyuanOptions: [],

				// 只能选择今天和之后日期
				jiuzhenriqiPickerOptions: {
					disabledDate(time) {
						return time.getTime() < Date.now() - 8.64e7;
					}
				},

				rules: {
					keshimingcheng: [
						{ required: true, message: '科室名称不能为空', trigger: 'blur' },
					],
					keshifenlei: [
					],
					touxiang: [
					],
					guahaoshijian: [
						{ required: true, message: '挂号时间不能为空', trigger: 'blur' },
					],
					guahaofei: [
						{ required: true, message: '挂号费不能为空', trigger: 'blur' },
						{ validator: this.$validate.isIntNumer, trigger: 'blur' },
					],
					jiuzhenriqi: [
						{ required: true, message: '就诊日期不能为空', trigger: 'blur' },
					],
					caozuozhuangtai: [
					],
					shengyuhaoyuan: [
						{ required: true, message: '挂号号源不能为空', trigger: 'blur' },
						{ validator: this.$validate.isIntNumer, trigger: 'blur' },
					],
					yishengzhanghao: [
					],
					yishengxingming: [
						{ required: true, message: '医生姓名不能为空', trigger: 'blur' },
					],
					zhicheng: [
					],
					huanzhezhanghao: [
					],
					huanzhexingming: [
					],
					huanzhedianhua: [
					],
					nianling: [
					],
					jiuzhenkahao: [
					],
					ispay: [
					],
				},
				centerType: false,
			};
		},
		computed: {



		},
		components: {
		},
		created() {
			if(this.$route.query.centerType){
				this.centerType = true
			}
			//this.bg();
			let type = this.$route.query.type ? this.$route.query.type : '';
			this.init(type);
			this.baseUrl = this.$config.baseUrl;
			this.ruleForm.guahaoshijian = this.getCurDateTime()
		},
		methods: {
			getMakeZero(s) {
				return s < 10 ? '0' + s : s;
			},
			// 下载
			download(file){
				window.open(`${file}`)
			},
			// 初始化
			init(type) {
				this.type = type;
				if(type=='cross'){
					var obj = JSON.parse(localStorage.getItem('crossObj'));
					for (var o in obj){
						if(o=='keshimingcheng'){
							this.ruleForm.keshimingcheng = obj[o];
							this.ro.keshimingcheng = true;
							continue;
						}
						if(o=='keshifenlei'){
							this.ruleForm.keshifenlei = obj[o];
							this.ro.keshifenlei = true;
							continue;
						}
						if(o=='touxiang'){
							this.ruleForm.touxiang = obj[o].split(",")[0];
							this.ro.touxiang = true;
							continue;
						}
						if(o=='guahaoshijian'){
							this.ruleForm.guahaoshijian = obj[o];
							this.ro.guahaoshijian = true;
							continue;
						}
						if(o=='guahaofei'){
							this.ruleForm.guahaofei = obj[o];
							this.ro.guahaofei = true;
							continue;
						}
						if(o=='jiuzhenriqi'){
							this.ruleForm.jiuzhenriqi = obj[o];
							this.ro.jiuzhenriqi = true;
							continue;
						}
						if(o=='caozuozhuangtai'){
							this.ruleForm.caozuozhuangtai = obj[o];
							this.ro.caozuozhuangtai = true;
							continue;
						}
						if(o=='shengyuhaoyuan'){
							this.ruleForm.shengyuhaoyuan = obj[o];
							this.ro.shengyuhaoyuan = true;
							continue;
						}
						if(o=='yishengzhanghao'){
							this.ruleForm.yishengzhanghao = obj[o];
							this.ro.yishengzhanghao = true;
							continue;
						}
						if(o=='yishengxingming'){
							this.ruleForm.yishengxingming = obj[o];
							this.ro.yishengxingming = true;
							continue;
						}
						if(o=='zhicheng'){
							this.ruleForm.zhicheng = obj[o];
							this.ro.zhicheng = true;
							continue;
						}
						if(o=='huanzhezhanghao'){
							this.ruleForm.huanzhezhanghao = obj[o];
							this.ro.huanzhezhanghao = true;
							continue;
						}
						if(o=='huanzhexingming'){
							this.ruleForm.huanzhexingming = obj[o];
							this.ro.huanzhexingming = true;
							continue;
						}
						if(o=='huanzhedianhua'){
							this.ruleForm.huanzhedianhua = obj[o];
							this.ro.huanzhedianhua = true;
							continue;
						}
						if(o=='nianling'){
							this.ruleForm.nianling = obj[o];
							this.ro.nianling = true;
							continue;
						}
						if(o=='jiuzhenkahao'){
							this.ruleForm.jiuzhenkahao = obj[o];
							this.ro.jiuzhenkahao = true;
							continue;
						}
					}
					this.ruleForm.shengyuhaoyuan = 0;
					this.ro.shengyuhaoyuan = false;
				}else if(type=='edit'){
					this.info()
				}
				// 获取用户信息
				this.$http.get(this.userTableName + '/session', {emulateJSON: true}).then(res => {
					if (res.data.code == 0) {
						var json = res.data.data;
						if((json.touxiang!=''&&json.touxiang) || json.touxiang==0){
							this.ruleForm.touxiang = json.touxiang;
							this.ro.touxiang = true;
						}
						if((json.huanzhezhanghao!=''&&json.huanzhezhanghao) || json.huanzhezhanghao==0){
							this.ruleForm.huanzhezhanghao = json.huanzhezhanghao;
							this.ro.huanzhezhanghao = true;
						}
						if((json.huanzhexingming!=''&&json.huanzhexingming) || json.huanzhexingming==0){
							this.ruleForm.huanzhexingming = json.huanzhexingming;
							this.ro.huanzhexingming = true;
						}
						if((json.huanzhedianhua!=''&&json.huanzhedianhua) || json.huanzhedianhua==0){
							this.ruleForm.huanzhedianhua = json.huanzhedianhua;
							this.ro.huanzhedianhua = true;
						}
						if((json.nianling!=''&&json.nianling) || json.nianling==0){
							this.ruleForm.nianling = json.nianling;
							this.ro.nianling = true;
						}
						if((json.jiuzhenkahao!=''&&json.jiuzhenkahao) || json.jiuzhenkahao==0){
							this.ruleForm.jiuzhenkahao = json.jiuzhenkahao;
							this.ro.jiuzhenkahao = true;
						}
					}
				});
				this.$http.get('option/keshifenlei/keshifenlei', {emulateJSON: true}).then(res => {
					if (res.data.code == 0) {
						this.keshifenleiOptions = res.data.data;
					}
				});
				this.caozuozhuangtaiOptions = "已操作,待操作".split(',')
				this.shengyuhaoyuanOptions = "1".split(',')

				if (localStorage.getItem('raffleType') && localStorage.getItem('raffleType') != null) {
					localStorage.removeItem('raffleType')
					setTimeout(() => {
						this.onSubmit()
					}, 300)
				}
			},

			// 多级联动参数
			// 多级联动参数
			info() {
				this.$http.get(`guahaoxinxi/detail/${this.$route.query.id}`, {emulateJSON: true}).then(res => {
					if (res.data.code == 0) {
						this.ruleForm = res.data.data;
					}
				});
			},
			// 提交
			async onSubmit() {
				if(!this.ruleForm.shengyuhaoyuan){
					this.$message.error("挂号号源不能为空");
					return
				}
				var obj = JSON.parse(localStorage.getItem('crossObj'));
				var table = localStorage.getItem('crossTable');
				obj.shengyuhaoyuan = obj.shengyuhaoyuan - this.ruleForm.shengyuhaoyuan
				if(obj.shengyuhaoyuan<0){
					this.$message.error("挂号号源不足");
					return
				}
				await this.$refs["ruleForm"].validate(async valid => {
					if(valid) {
						if(this.type=='cross'){
							var statusColumnName = localStorage.getItem('statusColumnName');
							var statusColumnValue = localStorage.getItem('statusColumnValue');
							if(statusColumnName && statusColumnName!='') {
								var obj = JSON.parse(localStorage.getItem('crossObj'));
								if(!statusColumnName.startsWith("[")) {
									for (var o in obj){
										if(o==statusColumnName){
											obj[o] = statusColumnValue;
										}
									}
									var table = localStorage.getItem('crossTable');
									await this.$http.post(table+'/update', obj).then(res => {});
								}
							}
						}
						// 跨表计算
						var obj = JSON.parse(localStorage.getItem('crossObj'));
						var table = localStorage.getItem('crossTable');

						obj.shengyuhaoyuan = Number((parseFloat(obj.shengyuhaoyuan) - parseFloat(this.ruleForm.shengyuhaoyuan)).toFixed(2))

						await this.$http.post(table+`/update`,obj).then(res => {});
						await this.$http.post(`guahaoxinxi/${this.ruleForm.id?'update':this.centerType?'save':'add'}`, this.ruleForm).then(async res => {
							if (res.data.code == 0) {
								this.$message({
									message: '操作成功',
									type: 'success',
									duration: 1500,
									onClose: () => {
										if(this.isBackAuth('guahaoxinxi','支付')&&this.type=='cross'){
											this.$confirm('是否跳转支付？') .then(_ => {
												let jumpParams = {
													id: res.data.data,
													centerType: 1
												}
												this.$router.push({path: '/index/guahaoxinxiDetail', query: jumpParams});
											}).catch(_ => {
												this.$router.go(-1);
											});
										}else {
											this.$router.go(-1);
										}
										
										
									}
								});
							} else {
								this.$message({
									message: res.data.msg,
									type: 'error',
									duration: 1500
								});
							}
						});
					}
				});
			},
			// 获取uuid
			getUUID () {
				return new Date().getTime();
			},
			// 返回
			back() {
				this.$router.go(-1);
			},
			touxiangUploadChange(fileUrls) {
				this.ruleForm.touxiang = fileUrls.replace(new RegExp(this.$config.baseUrl,"g"),"");
			},
		}
	};
</script>

<style rel="stylesheet/scss" lang="scss" scoped>
	.add-update-preview {
		padding: 20px;
		margin: 10px auto;
		max-width: 1200px;
		background: none;
		width: 100%;
		position: relative;
		.add-update-form {
			padding: 20px;
			background: #FFFFFF;
			display: flex;
			gap: 20px;
			width: 100%;
			position: relative;
			flex-wrap: wrap;
			.add-item.el-form-item {
				padding: 10px;
				margin: 0 0 10px;
				background: none;
				width: calc(50% - 10px);
				/deep/ .el-form-item__label {
					padding: 0 10px 0 0;
					color: #666;
					font-weight: 500;
					width: 120px;
					font-size: 14px;
					line-height: 40px;
					text-align: right;
				}
				/deep/ .el-form-item__content {
					margin-left: 120px;
				}
				.el-input {
					width: 100%;
				}
				.el-input /deep/ .el-input__inner {
					border: 0;
					border-radius: 4px;
					padding: 0 12px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-input /deep/ .el-input__inner[readonly="readonly"] {
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 0 12px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: rgba(85, 85, 127, 1.0);
					width: 400px;
					font-size: 14px;
					height: 40px;
				}
				.el-input-number /deep/ .el-input__inner {
					text-align: left;
					border: 0;
					border-radius: 4px;
					padding: 0 12px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-input-number /deep/ .is-disabled .el-input__inner {
					text-align: left;
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 0 12px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: rgba(85, 85, 127, 1.0);
					width: 400px;
					font-size: 14px;
					height: 40px;
				}
				.el-input-number /deep/ .el-input-number__decrease {
					display: none;
				}
				.el-input-number /deep/ .el-input-number__increase {
					display: none;
				}
				.el-select {
					width: 100%;
				}
				.el-select /deep/ .el-input__inner {
					border: 0;
					border-radius: 4px;
					padding: 0 10px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-select /deep/ .is-disabled .el-input__inner {
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 0 10px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: rgba(85, 85, 127, 1.0);
					background: #eee;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-date-editor {
					width: 100%;
				}
				.el-date-editor /deep/ .el-input__inner {
					border: 0;
					border-radius: 4px;
					padding: 0 10px 0 30px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				.el-date-editor /deep/ .el-input__inner[readonly="readonly"] {
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 0 10px 0 30px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: rgba(85, 85, 127, 1.0);
					background: #eee;
					width: 100%;
					font-size: 14px;
					height: 40px;
				}
				/deep/ .el-upload--picture-card {
					background: transparent;
					border: 0;
					border-radius: 0;
					width: auto;
					height: auto;
					line-height: initial;
					vertical-align: middle;
				}
				/deep/ .upload .upload-img {
					border: 1px dashed rgba(64, 158, 255, 1);
					cursor: pointer;
					border-radius: 6px;
					color: rgba(64, 158, 255, 1);
					width: 80px;
					font-size: 32px;
					line-height: 80px;
					text-align: center;
					height: 80px;
				}
				/deep/ .el-upload-list .el-upload-list__item {
					border: 1px dashed rgba(64, 158, 255, 1);
					cursor: pointer;
					border-radius: 6px;
					color: rgba(64, 158, 255, 1);
					width: 80px;
					font-size: 32px;
					line-height: 80px;
					text-align: center;
					height: 80px;
					font-size: 14px;
					line-height: 1.8;
				}
				/deep/ .el-upload .el-icon-plus {
					border: 1px dashed rgba(64, 158, 255, 1);
					cursor: pointer;
					border-radius: 6px;
					color: rgba(64, 158, 255, 1);
					width: 80px;
					font-size: 32px;
					line-height: 80px;
					text-align: center;
					height: 80px;
				}
				/deep/ .el-upload__tip {
					color: #838fa1;
				}
				.el-textarea /deep/ .el-textarea__inner {
					border: 0;
					border-radius: 4px;
					padding: 12px;
					box-shadow: 0 0 6px rgba(64, 158, 255, .5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 120px;
				}
				.el-textarea /deep/ .el-textarea__inner[readonly="readonly"] {
					border: 0;
					cursor: not-allowed;
					border-radius: 4px;
					padding: 12px;
					box-shadow: 0 0 6px rgba(85, 85, 127, 0.5);
					outline: none;
					color: #000;
					width: 100%;
					font-size: 14px;
					height: 120px;
				}
				/deep/ .el-input__inner::placeholder {
					color: #123;
					font-size: 16px;
				}
				/deep/ textarea::placeholder {
					color: #123;
					font-size: 16px;
				}
				.editor {
					background-color: #fff;
					border-radius: 0;
					padding: 0;
					box-shadow: 0 0 6px rgba(75,223,201,.5);
					margin: 0;
					width: 100%;
					border-color: #ccc;
					border-width: 0;
					border-style: solid;
					height: auto;
				}
				.upload-img {
					width: 150px;
					height: 150px;
				}
				.viewBtn {
					border: 0;
					cursor: pointer;
					padding: 0 10px;
					margin: 0;
					color: #fff;
					display: inline-block;
					font-size: 14px;
					line-height: 30px;
					border-radius: 4px;
					outline: none;
					background: #FE7715;
					width: auto;
					height: 30px;
				}
				.viewBtn:hover {
					color: #666;
					background: rgba(64, 158, 255, .5);
				}
				.unviewBtn {
					border: 0;
					cursor: pointer;
					padding: 0 10px;
					margin: 0;
					color: #fff;
					display: inline-block;
					font-size: 14px;
					line-height: 30px;
					border-radius: 4px;
					outline: none;
					background: rgba(85, 85, 127, 1.0);
					width: auto;
					height: 30px;
				}
				.unviewBtn:hover {
					color: #666;
					background: rgba(85, 85, 127, .5);
				}
			}
			.add-btn-item {
				padding: 0;
				margin: 0;
				.submitBtn {
					border: 0;
					cursor: pointer;
					border-radius: 4px;
					padding: 0 15px;
					margin: 0 20px 0 0;
					outline: none;
					background: #FE7715;
					display: inline-block;
					width: auto;
					font-size: 14px;
					line-height: 40px;
					height: 40px;
					.icon {
						color: rgba(255, 255, 255, 1);
					}
					.text {
						color: rgba(255, 255, 255, 1);
					}
				}
				.submitBtn:hover {
					background: rgba(64, 158, 255, .5);
					.icon {
						color: #000;
					}
					.text {
						color: #000;
					}
				}
				.closeBtn {
					border: none;
					cursor: pointer;
					border-radius: 4px;
					padding: 0 15px;
					margin: 0 20px 0 0;
					outline: none;
					background: #E8E8E8;
					display: inline-block;
					width: auto;
					font-size: 14px;
					line-height: 40px;
					height: 40px;
					.icon {
						color: #6E6E6E;
					}
					.text {
						color: #6E6E6E;
					}
				}
				.closeBtn:hover {
					color: rgba(64, 158, 255, .5);
					border-color: rgba(64, 158, 255, .5);
					.icon {
						color: rgba(64, 158, 255, 0.5);
					}
					.text {
						color: rgba(64, 158, 255, 0.5);
					}
				}
			}
		}
	}
	.el-date-editor.el-input {
		width: auto;
	}
</style>
