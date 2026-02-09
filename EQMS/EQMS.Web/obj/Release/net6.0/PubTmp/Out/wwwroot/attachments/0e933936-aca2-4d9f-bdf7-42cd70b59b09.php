
<script src="https://cdnjs.cloudflare.com/ajax/libs/crypto-js/3.1.9-1/crypto-js.js"></script>
<script src="https://code.jquery.com/jquery-3.6.4.min.js" integrity="sha256-oP6HI9z1XaZNBrJURtCoUT5SUnxFr8s3BzRl+cbzUq8=" crossorigin="anonymous"></script>
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery-cookie/1.4.1/jquery.cookie.min.js"></script>
<script type="text/javascript">
 

    
var  AppSecret="d3c56e972c3a2e06486b2e79da4c0603";
var date = new Date();
var y = date.getUTCFullYear();
var m = date.getUTCMonth() + 1;
m = m < 10 ? ('0' + m) : m;
var d = date.getUTCDate();
d = d < 10 ? ('0' + d) : d;
var h = date.getUTCHours();
h=h < 10 ? ('0' + h) : h;
var minute = date.getUTCMinutes();
minute = minute < 10 ? ('0' + minute) : minute; 
var second=date.getUTCSeconds(); 
second=second < 10 ? ('0' + second) : second; 
//Obtains the time in yyyy-mm-dd HH:mm:ss format.               
var timespan=y + '-' + m + '-' + d+'T'+h+':'+minute+':'+second+'Z';
var noncetime=y+m+d+h+minute+second+Math.random()*1000;
//var noncetime="wPh3ef91UBenwrF6b79AVh8Nf"
var nonveArray = CryptoJS.enc.Utf8.parse(noncetime);
var nonce=CryptoJS.enc.Base64.stringify(nonveArray);
var rawStr =nonce+timespan+AppSecret;    //Uncoded initial packet.
var wordArray = CryptoJS.enc.Utf8.parse(rawStr);
var SHA256 = CryptoJS.SHA256(wordArray);
//var SHA256Array = CryptoJS.enc.Utf8.parse(SHA256);
var base64 = CryptoJS.enc.Base64.stringify(SHA256);
	console.log ( base64 + ' - '+ nonce + ' - '+timespan);
 	
$.cookie('base64', base64, { expires: 1 });
$.cookie('nonce', nonce, { expires: 1 });
$.cookie('timespan', timespan, { expires: 1 });


</script>
<?php
$AppKey="c5cbe8cb-5ef4-42ca-b536-172dd64faaf6";

 $auth = 'Authorization: WSSE realm="SDP", profile="UsernameToken", type="Appkey"';
 $nonce = 'X-WSSE: UsernameToken Username="'.$AppKey.'", PasswordDigest="'.$_COOKIE['base64'].'", Nonce="'.$_COOKIE['nonce'].'", Created="'.$_COOKIE['timespan'].'"';
 
 $conv_id = "QueryResultMSG_".date('Ymdhis').uniqid();

$curl = curl_init();

curl_setopt_array($curl, array(
  CURLOPT_URL => 'https://uat-bgate.bkash.com:17112/apiaccess/Disbursement/V1.0.0/QueryDisbursementResult',
  CURLOPT_CAINFO => 'uat-bgate.bkash.com 2.pem',
  CURLOPT_SSLCERT => 'local-certificate.pem',
  CURLOPT_SSLKEY => 'key.pem',
  CURLOPT_RETURNTRANSFER => true,
  CURLOPT_ENCODING => '',
  CURLOPT_MAXREDIRS => 10,
  CURLOPT_TIMEOUT => 0,
  CURLOPT_FOLLOWLOCATION => true,
  CURLOPT_HTTP_VERSION => CURL_HTTP_VERSION_1_1,
  CURLOPT_CUSTOMREQUEST => 'POST',
  CURLOPT_POSTFIELDS =>'{
       "Header": {
              "Version":1.0,
              "CommandID":"QueryResultMessage",
              "OriginatorConversationID":"'.$conv_id.'",
              "Caller": {"Thirdparty":"B2C Disbursement AEP","Password":"UKmU2B7CNA34kR7LhdI4fHKNgf5L3vndQ/3jDaYDwgg7G27M1SVau/TleInaO8136llamlJL1dunsJI/xWdlc9OXvVx1v/l7Ejbdrn4Hv/woGD1iTH0zaUXfem8oqFVdAZMhaMyPe8/UHaBUZmeNX/RTTLpyDaGqhqTYGOebsAZiwu3M9t+aETOaLiu2dqvdlN+GeU7yGKyQo5EF4jZDZmD340EQq0ULoKWBf1SD1zlsnyakqSi1utWBv0JQ1FBfDr+9w8nl072ZQE8pK8bII3AY0j0/xwfof+z1rQdea/xv4qZ3Ms1jnA+0FLQWScMYt0WSx2JldnrbHg4w1YxuOUu/lKoQKFQWTR2gHEFhcGyqNr9X8sA1yVeqqxtHxiYM3Fd81DnPSrne9DIXCYsQPxSJDvmbIICliok8gVlxBo9zLSswTSJuyuR3d1fzcJQvZLSDKeyfvKVTacUnCKgxEsN/P5v5TaAV5t+qCEHDqOXhSfoY2W/X4/D/gYrReii40ba4sCeP7k90WNXwlNSi6cRb6/6gYsztBCiReZYINef244J/WeyWMss524Y9pK0TSViZ72wi13kqOMY5F8dIz68UZfFr7U1IIQrvQOTMNPznU0SlPcpMshmWh1MPfT+wbA7Db734WmwScskgynAh9C7p/LP2beT9L9+Ou3xZoNU=",
               "ResultURL": "http://10.96.73.12:9861"
				}
       },
       "Body": {
              "Initiator": {
                     "IdentifierType":11,
                     "Identifier":"aep_test_org_operator",
                    "SecurityCredential": "Y3s6uRSOMHpnXlTy5uCwBCrpOuwTTSjpjcwOGoqM2s0t4CoKMKz7IoygZzuh3n9+Tu/H/BFn3ppeSQQB+BdZXJgRIpwPBYpiqsyHP1cfYd/ZfmB1eerTWcxdhFWcfnCBKGZJopwd+Ls5SE8kFz6nK58VqWDEegPO/WBJCWW61BRCCqjM+EhiolOPF+YbjwVwEA+sgwjQOEaWlz9pus9zh5CsGTIm+fL9IHfCPlTFsEd646kMqi3HrRVu+CpTUPPeZ+Ta8JDUT2zwm00rhHCCX7l4hC1Hy56tU+cyk48c1l1UPxWc2ZJmyJnUvjGMj0BCk6ZtNQ8Jy6GL1d8UAM9b9T81Qyg36gg1C8y/RLdXXVLpm5FvPHh0CcBZZHKGp3IsRpeejyX4Ahk9BCH6rpYVNJ++6qxT2uyI3JXVf6+41TFSVxLFN//bW3T1Q8nOR3ILoEHhshI64sRn3hHqZ/+BelTRotJ/8thJzuLfWXwcqqSeyHyTEmG/2MlPqYeVBruCdSiqQ8C+WznaevvKbnD4FrLsiLh4ciXklz31kDpNzdPUpkNr61MmuU0oJYnFx1/qxJ9sdz/HBa/XoE4yzy8LqFaAs6ApbdJJUUKXFM/BF06hfj760pV/kCVF8ZaK3SLK5qyGAWq/W3NwbLfQq/269gjMTOAcFG+jlq6gQaFQEOE=",
                    "ShortCode":"AEP"
              },
              "QueryResultMessageRequest": {
                     "OriginatorConversationID":"Disbursement_20230412053002643641da00a52" // use current dated requested disbursement conv_id
              },
              "Reference": [{
			"Key": "firstName",
			"Value": "Test Customer"
		},
		{
			"Key": "lastName",
			"Value": "PGW Sandbox"
		}
              ]
       }
}',
  CURLOPT_HTTPHEADER => array(
    'Content-Type: application/json',
    $auth,
    $nonce,
    
      ),
));
echo "<pre>";
$response = curl_exec($curl);
curl_close($curl);

echo "Final response : $conv_id <br>";
echo "<pre>";
print_r(json_decode($response));

