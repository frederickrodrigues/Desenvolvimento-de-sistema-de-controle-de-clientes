 namespace Controle de clientes
  {
 public tring nome{get; set;}
 public tring endereco {get; set;}
 public loatvalor{get; protected set;}
 public loatvalor_imposto {get; protectedset;}
 public loattotal{get; protectedset;}
 public irtual void Pagar_Imposto(float v)
 {
 this.valor = v;
 this.valor_imposto = this.valor* 10 / 100;
 this.total = this.valor + this.valor_imposto;
 }
 }
 }